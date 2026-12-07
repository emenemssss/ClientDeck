using System.ComponentModel.DataAnnotations;
using ClientDeck.Core;
using ClientDeck.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClientDeck.Web.Pages.Requests;

[Authorize(Roles = "Client")]
public class CreateModel(ServiceRequestService requests, UserManager<ApplicationUser> users) : PageModel
{
    [BindProperty]
    public RequestInput Input { get; set; } = new();

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var clientId = users.GetUserId(User);
        if (clientId is null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        await requests.SubmitAsync(clientId, Input.Title, Input.Description, cancellationToken);
        return RedirectToPage("./Index");
    }

    public class RequestInput
    {
        [Required, StringLength(200)]
        public string Title { get; set; } = "";

        [Required, StringLength(4000)]
        public string Description { get; set; } = "";
    }
}
