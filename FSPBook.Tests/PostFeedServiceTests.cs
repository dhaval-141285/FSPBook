using System;
using System.Linq;
using System.Threading.Tasks;
using FSPBook.Data;
using FSPBook.Data.Entities;
using FSPBook.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FSPBook.Tests;

public class PostFeedServiceTests
{
    [Fact]
    public async Task GetPostsAsync_ReturnsNewestFirst_AndLimitsTheFirstPageToTen()
    {
        await using var context = CreateContext();
        var oldest = new DateTimeOffset(2021, 1, 1, 0, 0, 0, TimeSpan.Zero);
        context.Profile.Add(new Profile { Id = 1, FirstName = "Jane", LastName = "Doe", JobTitle = "Developer" });
        context.Post.AddRange(Enumerable.Range(1, 12).Select(id => new Post
        {
            Id = id,
            AuthorId = 1,
            Content = "Post " + id,
            DateTimePosted = oldest.AddHours(id)
        }));
        await context.SaveChangesAsync();

        var result = await new PostFeedService(context).GetPostsAsync(1);

        Assert.Equal(12, result.TotalCount);
        Assert.Equal(10, result.Items.Count);
        Assert.Equal(12, result.Items[0].Id);
        Assert.Equal(3, result.Items[9].Id);
        Assert.Equal("Jane Doe", result.Items[0].AuthorName);
        Assert.True(result.HasNext);
        Assert.False(result.HasPrevious);
    }

    [Fact]
    public async Task GetPostsAsync_SecondPage_ReturnsTheRemainingOlderPosts()
    {
        await using var context = CreateContext();
        context.Profile.Add(new Profile { Id = 1, FirstName = "John", LastName = "Smith", JobTitle = "Consultant" });
        context.Post.AddRange(Enumerable.Range(1, 12).Select(id => new Post
        {
            Id = id,
            AuthorId = 1,
            Content = "Post " + id,
            DateTimePosted = new DateTimeOffset(2021, 1, 1, 0, 0, 0, TimeSpan.Zero).AddMinutes(id)
        }));
        await context.SaveChangesAsync();

        var result = await new PostFeedService(context).GetPostsAsync(2);

        Assert.Equal(new[] { 2, 1 }, result.Items.Select(post => post.Id).ToArray());
        Assert.False(result.HasNext);
        Assert.True(result.HasPrevious);
    }

    [Fact]
    public async Task GetPostsAsync_TreatsAnInvalidPageAsTheFirstPage()
    {
        await using var context = CreateContext();
        context.Profile.Add(new Profile { Id = 1, FirstName = "Jane", LastName = "Doe", JobTitle = "Developer" });
        context.Post.Add(new Post
        {
            Id = 1,
            AuthorId = 1,
            Content = "Only post",
            DateTimePosted = DateTimeOffset.UtcNow
        });
        await context.SaveChangesAsync();

        var result = await new PostFeedService(context).GetPostsAsync(0);

        Assert.Equal(1, result.Page);
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task GetProfileAsync_ReturnsThatAuthorsPostsNewestFirst()
    {
        await using var context = CreateContext();
        context.Profile.AddRange(
            new Profile { Id = 1, FirstName = "Jane", LastName = "Doe", JobTitle = "Developer" },
            new Profile { Id = 2, FirstName = "John", LastName = "Smith", JobTitle = "Consultant" });
        context.Post.AddRange(
            new Post { Id = 1, AuthorId = 1, Content = "Older", DateTimePosted = new DateTimeOffset(2021, 3, 1, 9, 0, 0, TimeSpan.Zero) },
            new Post { Id = 2, AuthorId = 2, Content = "Someone else", DateTimePosted = new DateTimeOffset(2021, 3, 2, 9, 0, 0, TimeSpan.Zero) },
            new Post { Id = 3, AuthorId = 1, Content = "Newer", DateTimePosted = new DateTimeOffset(2021, 3, 3, 9, 0, 0, TimeSpan.Zero) });
        await context.SaveChangesAsync();

        var profile = await new PostFeedService(context).GetProfileAsync(1);

        Assert.Equal("Jane Doe", profile.FullName);
        Assert.Equal("Developer", profile.JobTitle);
        Assert.Equal(new[] { "Newer", "Older" }, profile.Posts.Select(post => post.Content).ToArray());
    }

    [Fact]
    public async Task GetProfileAsync_ReturnsNullWhenTheProfileDoesNotExist()
    {
        await using var context = CreateContext();

        var profile = await new PostFeedService(context).GetProfileAsync(99);

        Assert.Null(profile);
    }

    [Fact]
    public async Task ALaterContext_CanAddAPostWithoutCollidingWithExistingIds()
    {
        var options = new DbContextOptionsBuilder<Context>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using (var setup = new Context(options))
        {
            setup.Profile.Add(new Profile { FirstName = "Jane", LastName = "Doe", JobTitle = "Developer" });
            await setup.SaveChangesAsync();
            setup.Post.Add(new Post
            {
                AuthorId = setup.Profile.Single().Id,
                Content = "Seeded",
                DateTimePosted = new DateTimeOffset(2021, 1, 1, 9, 0, 0, TimeSpan.Zero)
            });
            await setup.SaveChangesAsync();
        }

        await using var next = new Context(options);
        next.Post.Add(new Post
        {
            AuthorId = next.Profile.Single().Id,
            Content = "Created later",
            DateTimePosted = new DateTimeOffset(2021, 1, 2, 9, 0, 0, TimeSpan.Zero)
        });
        await next.SaveChangesAsync();

        var feed = await new PostFeedService(next).GetPostsAsync(1);

        Assert.Equal(new[] { "Created later", "Seeded" }, feed.Items.Select(post => post.Content).ToArray());
    }

    private static Context CreateContext()
    {
        var options = new DbContextOptionsBuilder<Context>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new Context(options);
    }
}
