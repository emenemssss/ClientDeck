namespace ClientDeck.Core.Services;

public interface IAiConciergeService
{
    Task<string> AnswerAsync(string question, CancellationToken cancellationToken);
}
