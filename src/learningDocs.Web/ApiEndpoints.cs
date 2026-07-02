using learningDocs.Data;

namespace learningDocs;

public static class ApiEndpoints
{
    public static void MapTopicApiEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api/v1").WithTags("Topics");

        api.MapGet("/categories", (ITopicRepository repo) =>
        {
            var categories = repo.GetAllCategories();
            return Results.Ok(categories.Select(c => new
            {
                c.Order,
                c.Slug,
                c.Title,
                c.Icon,
                c.Description,
                TopicCount = c.Groups.Sum(g => g.Topics.Count),
                Groups = c.Groups.Select(g => g.Name)
            }));
        })
        .WithName("GetCategories")
        .WithSummary("Get all categories with topic counts")
        .Produces(200);

        api.MapGet("/categories/{slug}", (string slug, ITopicRepository repo) =>
        {
            var category = repo.GetCategory(slug);
            return category is null ? Results.NotFound() : Results.Ok(category);
        })
        .WithName("GetCategory")
        .WithSummary("Get a specific category with all topics")
        .Produces(200)
        .Produces(404);

        api.MapGet("/categories/{categorySlug}/topics/{topicSlug}", (string categorySlug, string topicSlug, ITopicRepository repo) =>
        {
            var topic = repo.GetTopic(categorySlug, topicSlug);
            return topic is null ? Results.NotFound() : Results.Ok(topic);
        })
        .WithName("GetTopic")
        .WithSummary("Get a specific topic with full content")
        .Produces(200)
        .Produces(404);

        api.MapGet("/search", (string? q, ITopicRepository repo) =>
        {
            if (string.IsNullOrWhiteSpace(q))
                return Results.BadRequest(new { error = "Query parameter 'q' is required" });

            var topics = repo.SearchTopics(q);
            return Results.Ok(new
            {
                query = q,
                count = topics.Count,
                results = topics.Select(t => new
                {
                    t.Slug,
                    t.Title,
                    t.CategorySlug,
                    t.Level,
                    t.Why
                })
            });
        })
        .WithName("SearchTopics")
        .WithSummary("Search topics by keyword")
        .Produces(200)
        .Produces(400);
    }
}
