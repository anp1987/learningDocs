using Microsoft.AspNetCore.Mvc.RazorPages;
using learningDocs.Data;
using learningDocs.Models;

namespace learningDocs.Pages;

public class IndexModel : PageModel
{
    private readonly ITopicRepository _repo;
    public IReadOnlyList<Category> Categories { get; private set; } = Array.Empty<Category>();
    public int TotalTopics { get; private set; }

    public IndexModel(ITopicRepository repo) => _repo = repo;

    public void OnGet()
    {
        Categories = _repo.GetAllCategories();
        TotalTopics = Categories.Sum(c => c.Groups.Sum(g => g.Topics.Count));
    }
}
