namespace learningDocs.Models;

public class Topic
{
    public string Slug { get; set; } = "";
    public string Title { get; set; } = "";
    public string CategorySlug { get; set; } = "";
    public string Why { get; set; } = "";
    public string When { get; set; } = "";
    public string Level { get; set; } = ""; // Master, Working Knowledge, Familiarity, Essential, etc.
    public List<string> KeyPoints { get; set; } = new();
    /// <summary>Detailed learning content — HTML string rendered on the topic detail page.</summary>
    public string Content { get; set; } = "";
    /// <summary>Architect / CTO perspective — strategic insight for senior roles.</summary>
    public string ArchitectPerspective { get; set; } = "";
    /// <summary>Common interview questions for this topic.</summary>
    public List<string> InterviewQuestions { get; set; } = new();
}

public class Category
{
    public int Order { get; set; }
    public string Slug { get; set; } = "";
    public string Title { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Description { get; set; } = "";
    public List<TopicGroup> Groups { get; set; } = new();
}

public class TopicGroup
{
    public string Name { get; set; } = "";
    public List<Topic> Topics { get; set; } = new();
}
