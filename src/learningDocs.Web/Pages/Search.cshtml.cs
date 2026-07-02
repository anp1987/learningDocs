using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using learningDocs.Data;
using learningDocs.Models;

namespace learningDocs.Pages;

public class SearchModel : PageModel
{
    private readonly ITopicRepository _repo;

    [BindProperty(SupportsGet = true)]
    public string? Q { get; set; }

    public IReadOnlyList<Category> MatchingCategories { get; private set; } = Array.Empty<Category>();
    public IReadOnlyList<Topic> MatchingTopics { get; private set; } = Array.Empty<Topic>();

    public SearchModel(ITopicRepository repo) => _repo = repo;

    public void OnGet()
    {
        if (!string.IsNullOrWhiteSpace(Q))
        {
            MatchingCategories = _repo.SearchCategories(Q);
            MatchingTopics = _repo.SearchTopics(Q);
        }
    }
}
