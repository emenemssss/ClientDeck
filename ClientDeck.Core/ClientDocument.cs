using System.ComponentModel.DataAnnotations;

namespace ClientDeck.Core;

public class ClientDocument
{
    public int Id { get; set; }

    [MaxLength(255)]
    public required string FileName { get; set; }

    [MaxLength(32)]
    public required string StoredFilePath { get; set; }

    [MaxLength(127)]
    public required string ContentType { get; set; }

    public required string ClientId { get; set; }
    public DateTime UploadedAt { get; set; }
}
