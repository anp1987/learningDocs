using FluentAssertions;
using learningDocs.Data;

namespace learningDocs.Tests;

public class MarkdownContentLoaderTests
{
    [Fact]
    public void LoadAllCategories_WithValidContentFolder_ShouldParseTopics()
    {
        // Arrange - use the actual Content folder
        var contentRoot = FindContentRoot();
        if (contentRoot is null)
        {
            // Skip if Content folder not found (e.g., running from bin/)
            return;
        }

        var loader = new MarkdownContentLoader(contentRoot);

        // Act
        var categories = loader.LoadAllCategories();

        // Assert
        categories.Should().NotBeEmpty();
        categories.Should().AllSatisfy(c =>
        {
            c.Slug.Should().NotBeNullOrWhiteSpace();
            c.Groups.Should().NotBeEmpty();
        });
    }

    [Fact]
    public void LoadAllCategories_WithNonExistentFolder_ShouldReturnEmpty()
    {
        var loader = new MarkdownContentLoader("/non/existent/path");

        var categories = loader.LoadAllCategories();

        categories.Should().BeEmpty();
    }

    private static string? FindContentRoot()
    {
        var dir = Directory.GetCurrentDirectory();
        while (dir != null)
        {
            var contentPath = Path.Combine(dir, "Content");
            if (Directory.Exists(contentPath))
                return contentPath;
            dir = Directory.GetParent(dir)?.FullName;
        }
        return null;
    }
}
