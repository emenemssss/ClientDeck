using ClientDeck.Core;
using ClientDeck.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClientDeck.Web.Pages.Requests;

[Authorize(Roles = "Client,Admin")]
public class IndexModel(ServiceRequestService requests, UserManager<ApplicationUser> users) : PageModel
{
    public bool IsAdmin => User.IsInRole("Admin");

    public IReadOnlyList<ServiceRequest> Requests { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        if (IsAdmin)
        {
            Requests = await requests.ListAllAsync(cancellationToken);
            return Page();
        }

        var clientId = users.GetUserId(User);
        if (clientId is null)
        {
            return Forbid();
        }

        Requests = await requests.ListForClientAsync(clientId, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostUpdateStatusAsync(
        int id, ServiceRequestStatus? status, CancellationToken cancellationToken)
    {
        if (!IsAdmin)
        {
            return Forbid();
        }

        if (!ModelState.IsValid || status is null || !Enum.IsDefined(status.Value))
        {
            return BadRequest("Select a valid request status.");
        }

        if (!await requests.UpdateStatusAsync(id, status.Value, cancellationToken))
        {
            return NotFound();
        }

        TempData["StatusMessage"] = "Request status updated.";
        return RedirectToPage();
    }
}
