namespace CatalogoDeLivros.App.Models;

public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    // Optional exception details for display on the friendly error page (development only)
    public string? Exception { get; set; }
}
