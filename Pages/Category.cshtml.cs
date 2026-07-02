using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using learningDocs.Data;
using learningDocs.Models;

namespace learningDocs.Pages;

public class CategoryModel : PageModel
{
    private readonly ITopicRepository _repo;
    public Category? Category { get; private set; }

    public CategoryModel(ITopicRepository repo) => _repo = repo;

    public IActionResult OnGet(string slug)
    {
        Category = _repo.GetCategory(slug);
        if (Category is null) return NotFound();
        return Page();
    }
}
