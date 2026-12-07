using System.Net.Http.Headers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ClientDeck.Core.Services;

public class ClientDocumentService(
    ApplicationDbContext context,
    UserManager<ApplicationUser> users,
    IHostEnvironment environment,
    ILogger<ClientDocumentService> logger)
{
    public const long MaxUploadBytes = 20 * 1024 * 1024;
    private readonly string _uploadDirectory = Path.Combine(environment.ContentRootPath, "App_Data", "uploads");

    public async Task<IReadOnlyList<ApplicationUser>> ListClientsAsync()
    {
        var clients = await users.GetUsersInRoleAsync("Client");
        return clients.OrderBy(client => client.Email ?? client.UserName).ToArray();
    }

    public async Task<IReadOnlyList<ClientDocument>> ListForClientAsync(
        string clientId, CancellationToken cancellationToken)
    {
        return await context.ClientDocuments.AsNoTracking()
            .Where(document => document.ClientId == clientId)
            .OrderByDescending(document => document.UploadedAt)
            .ThenByDescending(document => document.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<string?> UploadAsync(
        string clientId, string fileName, string contentType, long length, Stream source,
        CancellationToken cancellationToken)
    {
        var client = await users.FindByIdAsync(clientId);
        if (client is null || !await users.IsInRoleAsync(client, "Client"))
        {
            return "Select a valid client.";
        }

        fileName = Path.GetFileName(fileName.Replace('\\', '/')).Trim();
        if (fileName is "" or "." or ".." || fileName.Length > 255 || fileName.Any(char.IsControl))
        {
            return "Choose a file with a valid name of 255 characters or fewer.";
        }

        if (length <= 0 || length > MaxUploadBytes)
        {
            return "Choose a nonempty file up to 20 MB.";
        }

        var storedFilePath = Guid.NewGuid().ToString("N");
        var path = Path.Combine(_uploadDirectory, storedFilePath);
        var fileCreated = false;

        try
        {
            Directory.CreateDirectory(_uploadDirectory);
            await using (var destination = new FileStream(path, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, bufferSize: 81920, useAsync: true))
            {
                fileCreated = true;
                await source.CopyToAsync(destination, cancellationToken);
            }

            context.ClientDocuments.Add(new ClientDocument
            {
                ClientId = clientId,
                FileName = fileName,
                StoredFilePath = storedFilePath,
                ContentType = MediaTypeHeaderValue.TryParse(contentType, out var mediaType)
                    && mediaType.MediaType is { Length: <= 127 } type ? type : "application/octet-stream",
                UploadedAt = DateTime.UtcNow
            });

            await context.SaveChangesAsync(cancellationToken);
            return null;
        }
        catch
        {
            if (fileCreated)
            {
                try
                {
                    File.Delete(path);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    logger.LogWarning(exception, "Could not remove an incomplete vault upload.");
                }
            }

            throw;
        }
    }

    public async Task<(ClientDocument Document, Stream Content)?> OpenForClientAsync(
        int id, string clientId, CancellationToken cancellationToken)
    {
        var document = await context.ClientDocuments.AsNoTracking()
            .SingleOrDefaultAsync(document => document.Id == id && document.ClientId == clientId, cancellationToken);

        if (document is null || !Guid.TryParseExact(document.StoredFilePath, "N", out _))
        {
            return null;
        }

        try
        {
            return (document, File.OpenRead(Path.Combine(_uploadDirectory, document.StoredFilePath)));
        }
        catch (IOException exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
    }
}
