using learningDocs.Models;

namespace learningDocs.Data;

public interface ITopicRepository
{
    IReadOnlyList<Category> GetAllCategories();
    Category? GetCategory(string slug);
    Topic? GetTopic(string categorySlug, string topicSlug);
    IReadOnlyList<Topic> SearchTopics(string query);
    IReadOnlyList<Category> SearchCategories(string query);
}
