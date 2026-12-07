using ClientDeck.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClientDeck.Web.Pages;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[RequestSizeLimit(16 * 1024)]
public class ConciergeModel(IAiConciergeService concierge) : PageModel
{
    public IActionResult OnGet() => NotFound();

    public async Task<IActionResult> OnPostAsync(string? question, CancellationToken cancellationToken)
    {
        question = question?.Trim();
        if (string.IsNullOrEmpty(question) || question.Length > 1000)
        {
            return BadRequest(new { message = "Enter a question of 1,000 characters or fewer." });
        }

        var answer = await concierge.AnswerAsync(question, cancellationToken);
        return new JsonResult(new { message = answer });
    }
}
