using System.Threading.Tasks;
using FSPBook.Models;
using FSPBook.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FSPBook.Pages;

public class ProfileModel : PageModel
{
    private readonly PostFeedService _postFeed;

    public ProfileModel(PostFeedService postFeed)
    {
        _postFeed = postFeed;
    }

    public ProfileDetails Profile { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Profile = await _postFeed.GetProfileAsync(id, HttpContext.RequestAborted);
        if (Profile == null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
        }

        return Page();
    }
}
