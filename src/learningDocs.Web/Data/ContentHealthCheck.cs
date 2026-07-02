using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace learningDocs.Data;

public class ContentHealthCheck : IHealthCheck
{
    private readonly ITopicRepository _repo;

    public ContentHealthCheck(ITopicRepository repo) => _repo = repo;

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var categories = _repo.GetAllCategories();

        if (categories.Count == 0)
            return Task.FromResult(HealthCheckResult.Unhealthy("No categories loaded"));

        var totalTopics = categories.Sum(c => c.Groups.Sum(g => g.Topics.Count));

        var data = new Dictionary<string, object>
        {
            ["categories"] = categories.Count,
            ["topics"] = totalTopics
        };

        return Task.FromResult(HealthCheckResult.Healthy($"{totalTopics} topics across {categories.Count} categories", data));
    }
}
