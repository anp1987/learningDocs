using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using learningDocs.Models;

namespace learningDocs.Data;

/// <summary>
/// Loads topic content from markdown files in the Content/ folder.
/// Each .md file has YAML frontmatter with metadata and HTML body as content.
/// </summary>
public class MarkdownContentLoader
{
    private readonly string _contentRoot;
    private readonly IDeserializer _yamlDeserializer;

    public MarkdownContentLoader(string contentRoot)
    {
        _contentRoot = contentRoot;
        _yamlDeserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();
    }

    /// <summary>
    /// Loads all topic data from markdown files organized by category folders.
    /// Returns categories with fully populated topics.
    /// </summary>
    public List<Category> LoadAllCategories()
    {
        var categories = new Dictionary<string, CategoryBuilder>();

        if (!Directory.Exists(_contentRoot))
            return new List<Category>();

        foreach (var categoryDir in Directory.GetDirectories(_contentRoot))
        {
            var categorySlug = Path.GetFileName(categoryDir);
            var mdFiles = Directory.GetFiles(categoryDir, "*.md");

            foreach (var file in mdFiles)
            {
                var topicData = ParseMarkdownFile(file);
                if (topicData == null) continue;

                // Use category slug from frontmatter, fallback to folder name
                var catSlug = topicData.Category ?? categorySlug;

                if (!categories.TryGetValue(catSlug, out var builder))
                {
                    builder = new CategoryBuilder { Slug = catSlug };
                    categories[catSlug] = builder;
                }

                builder.Topics.Add(topicData);
            }
        }

        // Also load _category.yml metadata if present
        foreach (var categoryDir in Directory.GetDirectories(_contentRoot))
        {
            var metaFile = Path.Combine(categoryDir, "_category.yml");
            if (File.Exists(metaFile))
            {
                var yaml = File.ReadAllText(metaFile);
                var meta = _yamlDeserializer.Deserialize<CategoryMeta>(yaml);
                var slug = Path.GetFileName(categoryDir);
                if (categories.TryGetValue(slug, out var builder))
                {
                    builder.Order = meta.Order;
                    builder.Title = meta.Title ?? "";
                    builder.Icon = meta.Icon ?? "";
                    builder.Description = meta.Description ?? "";
                    builder.GroupOrder = meta.Groups ?? new List<string>();
                }
            }
        }

        return categories.Values
            .Select(b => b.Build())
            .OrderBy(c => c.Order)
            .ToList();
    }

    /// <summary>
    /// Enriches existing categories with content from markdown files.
    /// Topics are matched by category slug + topic slug.
    /// </summary>
    public void EnrichCategories(List<Category> categories)
    {
        if (!Directory.Exists(_contentRoot)) return;

        var topicLookup = categories
            .SelectMany(c => c.Groups.SelectMany(g => g.Topics))
            .ToDictionary(t => $"{t.CategorySlug}/{t.Slug}");

        foreach (var categoryDir in Directory.GetDirectories(_contentRoot))
        {
            foreach (var file in Directory.GetFiles(categoryDir, "*.md"))
            {
                var topicData = ParseMarkdownFile(file);
                if (topicData == null) continue;

                var key = $"{topicData.Category}/{topicData.Slug}";
                if (topicLookup.TryGetValue(key, out var topic))
                {
                    if (!string.IsNullOrWhiteSpace(topicData.Content))
                        topic.Content = topicData.Content;
                    if (!string.IsNullOrWhiteSpace(topicData.ArchitectPerspective))
                        topic.ArchitectPerspective = topicData.ArchitectPerspective;
                    if (topicData.InterviewQuestions.Count > 0)
                        topic.InterviewQuestions = topicData.InterviewQuestions;
                }
            }
        }
    }

    private TopicFileData? ParseMarkdownFile(string filePath)
    {
        var content = File.ReadAllText(filePath);

        // Split frontmatter from body
        if (!content.StartsWith("---", StringComparison.Ordinal))
            return null;

        var endIndex = content.IndexOf("---", 3, StringComparison.Ordinal);
        if (endIndex < 0) return null;

        var yamlSection = content[3..endIndex].Trim();
        var bodySection = content[(endIndex + 3)..].Trim();

        try
        {
            var frontmatter = _yamlDeserializer.Deserialize<TopicFrontmatter>(yamlSection);
            if (frontmatter == null) return null;

            return new TopicFileData
            {
                Slug = frontmatter.Slug ?? Path.GetFileNameWithoutExtension(filePath),
                Title = frontmatter.Title ?? "",
                Category = frontmatter.Category ?? "",
                Level = frontmatter.Level ?? "",
                Why = frontmatter.Why ?? "",
                When = frontmatter.When ?? "",
                KeyPoints = frontmatter.KeyPoints ?? new List<string>(),
                InterviewQuestions = frontmatter.InterviewQuestions ?? new List<string>(),
                ArchitectPerspective = frontmatter.ArchitectPerspective ?? "",
                Content = bodySection
            };
        }
        catch
        {
            // Skip files with invalid frontmatter
            return null;
        }
    }

    // ─── Internal DTOs ────────────────────────────────────────────────

    private sealed class TopicFrontmatter
    {
        public string? Slug { get; set; }
        public string? Title { get; set; }
        public string? Category { get; set; }
        public string? Level { get; set; }
        public string? Why { get; set; }
        public string? When { get; set; }
        public List<string>? KeyPoints { get; set; }
        public List<string>? InterviewQuestions { get; set; }
        public string? ArchitectPerspective { get; set; }
    }

    private sealed class CategoryMeta
    {
        public int Order { get; set; }
        public string? Title { get; set; }
        public string? Icon { get; set; }
        public string? Description { get; set; }
        public List<string>? Groups { get; set; }
    }

    private sealed class CategoryBuilder
    {
        public string Slug { get; set; } = "";
        public int Order { get; set; }
        public string Title { get; set; } = "";
        public string Icon { get; set; } = "";
        public string Description { get; set; } = "";
        public List<string> GroupOrder { get; set; } = new();
        public List<TopicFileData> Topics { get; set; } = new();

        public Category Build()
        {
            // Group topics by their Level
            var grouped = Topics
                .GroupBy(t => t.Level)
                .OrderBy(g => GroupOrder.IndexOf(g.Key) is var idx && idx >= 0 ? idx : 999)
                .Select(g => new TopicGroup
                {
                    Name = g.Key,
                    Topics = g.Select(t => new Topic
                    {
                        Slug = t.Slug,
                        Title = t.Title,
                        CategorySlug = Slug,
                        Level = t.Level,
                        Why = t.Why,
                        When = t.When,
                        KeyPoints = t.KeyPoints,
                        Content = t.Content,
                        ArchitectPerspective = t.ArchitectPerspective,
                        InterviewQuestions = t.InterviewQuestions
                    }).ToList()
                }).ToList();

            return new Category
            {
                Order = Order,
                Slug = Slug,
                Title = string.IsNullOrEmpty(Title) ? Slug : Title,
                Icon = Icon,
                Description = Description,
                Groups = grouped
            };
        }
    }
}

public class TopicFileData
{
    public string Slug { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Level { get; set; } = "";
    public string Why { get; set; } = "";
    public string When { get; set; } = "";
    public List<string> KeyPoints { get; set; } = new();
    public List<string> InterviewQuestions { get; set; } = new();
    public string ArchitectPerspective { get; set; } = "";
    public string Content { get; set; } = "";
}
