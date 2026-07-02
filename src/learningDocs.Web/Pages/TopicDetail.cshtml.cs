using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using learningDocs.Data;
using learningDocs.Models;

namespace learningDocs.Pages;

public class TopicDetailModel : PageModel
{
    private readonly ITopicRepository _repo;
    public Topic? Topic { get; private set; }
    public Category? Category { get; private set; }

    public TopicDetailModel(ITopicRepository repo) => _repo = repo;

    public IActionResult OnGet(string category, string slug)
    {
        Category = _repo.GetCategory(category);
        if (Category is null) return NotFound();

        Topic = _repo.GetTopic(category, slug);
        if (Topic is null) return NotFound();
        return Page();
    }
}
