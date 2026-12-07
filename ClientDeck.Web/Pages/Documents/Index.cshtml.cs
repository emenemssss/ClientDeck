using System.ComponentModel.DataAnnotations;
using ClientDeck.Core;
using ClientDeck.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClientDeck.Web.Pages.Documents;

[Authorize(Roles = "Client,Admin")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[RequestSizeLimit(ClientDocumentService.MaxUploadBytes + 64 * 1024)]
public class IndexModel(ClientDocumentService vault, UserManager<ApplicationUser> users) : PageModel
{
    [BindProperty, Display(Name = "Client"), Required]
    public string ClientId { get; set; } = "";

    [BindProperty, Display(Name = "File"), Required]
    public IFormFile? UploadFile { get; set; }

    public bool IsClient => User.IsInRole("Client");
    public bool IsAdmin => User.IsInRole("Admin");
    public IReadOnlyList<SelectListItem> Clients { get; private set; } = [];
    public IReadOnlyList<ClientDocument> Documents { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        if (IsAdmin)
        {
            await LoadClientsAsync();
        }

        if (!IsClient)
        {
            return Page();
        }

        var clientId = users.GetUserId(User);
        if (clientId is null)
        {
            return Forbid();
        }

        Documents = await vault.ListForClientAsync(clientId, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostUploadAsync(CancellationToken cancellationToken)
    {
        if (!IsAdmin)
        {
            return Forbid();
        }

        if (ModelState.IsValid && UploadFile is not null)
        {
            await using var stream = UploadFile.OpenReadStream();
            var error = await vault.UploadAsync(ClientId, UploadFile.FileName, UploadFile.ContentType,
                UploadFile.Length, stream, cancellationToken);

            if (error is null)
            {
                TempData["UploadMessage"] = "Document uploaded.";
                return RedirectToPage();
            }

            ModelState.AddModelError(string.Empty, error);
        }

        return await OnGetAsync(cancellationToken);
    }

    public async Task<IActionResult> OnGetDownloadAsync(int id, CancellationToken cancellationToken)
    {
        var clientId = users.GetUserId(User);
        if (!IsClient || clientId is null)
        {
            return Forbid();
        }

        var download = await vault.OpenForClientAsync(id, clientId, cancellationToken);
        if (download is not { } file)
        {
            return NotFound();
        }

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return File(file.Content, "application/octet-stream", file.Document.FileName);
    }

    private async Task LoadClientsAsync()
    {
        var clients = await vault.ListClientsAsync();
        Clients = clients.Select(client => new SelectListItem(client.Email ?? client.UserName ?? client.Id, client.Id))
            .ToArray();
    }
}
