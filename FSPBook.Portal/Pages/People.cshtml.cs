using System.Collections.Generic;
using System.Threading.Tasks;
using FSPBook.Models;
using FSPBook.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FSPBook.Pages;

public class PeopleModel : PageModel
{
    private readonly PostFeedService _postFeed;

    public PeopleModel(PostFeedService postFeed)
    {
        _postFeed = postFeed;
    }

    public IReadOnlyList<ProfileSummary> People { get; private set; }

    public async Task OnGetAsync()
    {
        People = await _postFeed.GetProfilesAsync(HttpContext.RequestAborted);
    }
}
