namespace ClientDeck.Core;

public interface ITenantConfig
{
    string BrandName { get; }
    string PrimaryColor { get; }
    string AccentColor { get; }
    string SupportEmail { get; }
    IReadOnlyList<TenantFaq> Faqs { get; }
}

public sealed class TenantFaq
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}

public sealed class TenantConfig : ITenantConfig
{
    public string BrandName { get; set; } = "ClientDeck";
    public string PrimaryColor { get; set; } = "#0f172a";
    public string AccentColor { get; set; } = "#2563eb";
    public string SupportEmail { get; set; } = "support@example.com";
    public IReadOnlyList<TenantFaq> Faqs { get; set; } = Array.Empty<TenantFaq>();
}
