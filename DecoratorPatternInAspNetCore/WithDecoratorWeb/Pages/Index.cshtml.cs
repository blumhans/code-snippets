using Microsoft.AspNetCore.Mvc.RazorPages;
using WithDecoratorWeb.Services;

namespace WithDecoratorWeb.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IHomeContentService _homeContentService;

    public string PageTitle { get; set; } = string.Empty;

    public IndexModel(ILogger<IndexModel> logger, IHomeContentService homeContentService)
    {
        _logger = logger;
        _homeContentService = homeContentService;
    }

    public async Task OnGetAsync()
    {
        this.PageTitle = await _homeContentService.GetContentAsync();
    }
}