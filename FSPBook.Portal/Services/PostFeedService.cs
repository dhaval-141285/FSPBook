using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FSPBook.Data;
using FSPBook.Data.Entities;
using FSPBook.Models;
using Microsoft.EntityFrameworkCore;

namespace FSPBook.Services;

public class PostFeedService
{
    public const int PageSize = 10;

    private readonly Context _context;

    public PostFeedService(Context context)
    {
        _context = context;
    }

    public async Task<PagedPosts> GetPostsAsync(int page, CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            page = 1;
        }

        var posts = _context.Post.AsNoTracking();
        var totalCount = await posts.CountAsync(cancellationToken);

        var items = await Ordered(posts)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(post => new PostListItem
            {
                Id = post.Id,
                Content = post.Content,
                DateTimePosted = post.DateTimePosted,
                AuthorId = post.AuthorId,
                AuthorName = post.Author.FirstName + " " + post.Author.LastName
            })
            .ToListAsync(cancellationToken);

        return new PagedPosts(items, page, PageSize, totalCount);
    }

    public async Task<IReadOnlyList<ProfileSummary>> GetProfilesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Profile.AsNoTracking()
            .OrderBy(profile => profile.FirstName)
            .ThenBy(profile => profile.LastName)
            .Select(profile => new ProfileSummary
            {
                Id = profile.Id,
                FullName = profile.FirstName + " " + profile.LastName,
                JobTitle = profile.JobTitle
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProfileDetails> GetProfileAsync(int profileId, CancellationToken cancellationToken = default)
    {
        var profile = await _context.Profile.AsNoTracking()
            .Where(item => item.Id == profileId)
            .Select(item => new ProfileDetails
            {
                Id = item.Id,
                FullName = item.FirstName + " " + item.LastName,
                JobTitle = item.JobTitle
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (profile == null)
        {
            return null;
        }

        profile.Posts = await Ordered(_context.Post.AsNoTracking().Where(post => post.AuthorId == profileId))
            .Select(post => new PostListItem
            {
                Id = post.Id,
                Content = post.Content,
                DateTimePosted = post.DateTimePosted,
                AuthorId = post.AuthorId,
                AuthorName = profile.FullName
            })
            .ToListAsync(cancellationToken);

        return profile;
    }

    private static IOrderedQueryable<Post> Ordered(IQueryable<Post> posts)
    {
        return posts
            .OrderByDescending(post => post.DateTimePosted)
            .ThenByDescending(post => post.Id);
    }
}
