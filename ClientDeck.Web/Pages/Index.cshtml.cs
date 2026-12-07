using ClientDeck.Core;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClientDeck.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ITenantConfig _tenantConfig;

    public IndexModel(ITenantConfig tenantConfig)
    {
        _tenantConfig = tenantConfig;
    }

    public string SupportEmail => _tenantConfig.SupportEmail;

    public void OnGet()
    {
    }
}
