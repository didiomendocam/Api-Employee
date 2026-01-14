namespace Domain.Interfaces;

/// <summary>
/// Interface for application metrics
/// Following Hexagonal Architecture - Domain defines the contract
/// </summary>
public interface IMetricsService
{
    void RecordHttpRequest(string method, string endpoint, int statusCode, double duration);
    void IncrementActiveRequests();
    void DecrementActiveRequests();
    void RecordEmployeeOperation(string operation, string status, double duration);
    void RecordAuthenticationAttempt(string status);
    void SetEmployeesByRole(string role, double count);
    void RecordDatabaseQuery(string operation, double duration);
    void RecordError(string type, string endpoint);
    void RecordMemoryUsage(string type, long bytes);
}
