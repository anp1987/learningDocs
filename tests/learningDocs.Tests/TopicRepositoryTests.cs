using FluentAssertions;
using learningDocs.Data;

namespace learningDocs.Tests;

public class TopicRepositoryTests
{
    private readonly ITopicRepository _repo;

    public TopicRepositoryTests()
    {
        _repo = new TopicRepository();
    }

    [Fact]
    public void GetAllCategories_ShouldReturnNonEmptyList()
    {
        var categories = _repo.GetAllCategories();

        categories.Should().NotBeEmpty();
        categories.Should().AllSatisfy(c =>
        {
            c.Slug.Should().NotBeNullOrWhiteSpace();
            c.Title.Should().NotBeNullOrWhiteSpace();
        });
    }

    [Fact]
    public void GetAllCategories_ShouldHaveOrderedCategories()
    {
        var categories = _repo.GetAllCategories();

        categories.Should().BeInAscendingOrder(c => c.Order);
    }

    [Theory]
    [InlineData("architecture")]
    [InlineData("programming-languages")]
    [InlineData("dotnet-ecosystem")]
    public void GetCategory_WithValidSlug_ShouldReturnCategory(string slug)
    {
        var category = _repo.GetCategory(slug);

        category.Should().NotBeNull();
        category!.Slug.Should().Be(slug);
        category.Groups.Should().NotBeEmpty();
    }

    [Fact]
    public void GetCategory_WithInvalidSlug_ShouldReturnNull()
    {
        var category = _repo.GetCategory("non-existent-category");

        category.Should().BeNull();
    }

    [Theory]
    [InlineData("architecture", "monolith")]
    [InlineData("programming-languages", "csharp")]
    public void GetTopic_WithValidSlugs_ShouldReturnTopic(string categorySlug, string topicSlug)
    {
        var topic = _repo.GetTopic(categorySlug, topicSlug);

        topic.Should().NotBeNull();
        topic!.Slug.Should().Be(topicSlug);
        topic.Title.Should().NotBeNullOrWhiteSpace();
        topic.Why.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void GetTopic_WithInvalidSlugs_ShouldReturnNull()
    {
        var topic = _repo.GetTopic("architecture", "non-existent-topic");

        topic.Should().BeNull();
    }

    [Theory]
    [InlineData("C#")]
    [InlineData("microservices")]
    [InlineData("async")]
    public void SearchTopics_WithValidQuery_ShouldReturnResults(string query)
    {
        var results = _repo.SearchTopics(query);

        results.Should().NotBeEmpty();
    }

    [Fact]
    public void SearchTopics_WithEmptyQuery_ShouldReturnEmpty()
    {
        var results = _repo.SearchTopics("");

        results.Should().BeEmpty();
    }

    [Fact]
    public void AllTopics_ShouldHaveRequiredFields()
    {
        var categories = _repo.GetAllCategories();
        var allTopics = categories.SelectMany(c => c.Groups.SelectMany(g => g.Topics));

        allTopics.Should().AllSatisfy(t =>
        {
            t.Slug.Should().NotBeNullOrWhiteSpace("every topic needs a slug");
            t.Title.Should().NotBeNullOrWhiteSpace("every topic needs a title");
            t.CategorySlug.Should().NotBeNullOrWhiteSpace("every topic needs a category slug");
            t.Why.Should().NotBeNullOrWhiteSpace("every topic needs a 'why'");
            t.KeyPoints.Should().NotBeEmpty("every topic needs key points");
        });
    }
}
