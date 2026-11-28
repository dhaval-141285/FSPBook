using System.Threading.Tasks;
using FSPBook.Models;
using FSPBook.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FSPBook.Pages;

public class IndexModel : PageModel
{
    private readonly PostFeedService _postFeed;
    private readonly INewsFeed _newsFeed;

    public IndexModel(PostFeedService postFeed, INewsFeed newsFeed)
    {
        _postFeed = postFeed;
        _newsFeed = newsFeed;
    }

    public PagedPosts Posts { get; private set; }
    public NewsFeedResult News { get; private set; }

    public async Task OnGetAsync(int pageNumber = 1)
    {
        var postsTask = _postFeed.GetPostsAsync(pageNumber, HttpContext.RequestAborted);
        var newsTask = _newsFeed.GetTechnologyHeadlinesAsync(HttpContext.RequestAborted);

        Posts = await postsTask;
        News = await newsTask;
    }
}
