using Microsoft.EntityFrameworkCore;

namespace ClientDeck.Core.Services;

public class ServiceRequestService(ApplicationDbContext context)
{
    public async Task<IReadOnlyList<ServiceRequest>> ListForClientAsync(
        string clientId, CancellationToken cancellationToken)
    {
        return await OrderedRequests()
            .Where(request => request.ClientId == clientId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ServiceRequest>> ListAllAsync(CancellationToken cancellationToken)
    {
        return await OrderedRequests().ToListAsync(cancellationToken);
    }

    public async Task SubmitAsync(
        string clientId, string title, string description, CancellationToken cancellationToken)
    {
        context.ServiceRequests.Add(new ServiceRequest
        {
            ClientId = clientId,
            Title = title.Trim(),
            Description = description.Trim(),
            Status = ServiceRequestStatus.Submitted,
            CreatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateStatusAsync(
        int id, ServiceRequestStatus status, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status));
        }

        var updated = await context.ServiceRequests
            .Where(request => request.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(request => request.Status, status), cancellationToken);

        return updated > 0;
    }

    private IQueryable<ServiceRequest> OrderedRequests() => context.ServiceRequests.AsNoTracking()
        .OrderByDescending(request => request.CreatedAt)
        .ThenByDescending(request => request.Id);
}
