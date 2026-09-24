namespace IncidentIQ.Core.Interfaces
{
    public interface IAIService
    {
        Task<string> AskAsync(string conversationId, string prompt);
    }
}
