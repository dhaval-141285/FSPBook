using FSPBook.Data;
using FSPBook.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FSPBook.Utilities;
internal static class SeedData
{
    public static void Seed(IServiceProvider serviceProvider)
    {
        using (var context = new Context(
            serviceProvider.GetRequiredService<
                DbContextOptions<Context>>()))
        {
            if (context.Profile.Count() == 0)
            {
                var profiles = new List<Profile> {
                    new Profile { Id = 1, FirstName = "Jane", LastName = "Doe", JobTitle = "Developer" },
                    new Profile { Id = 2, FirstName = "John", LastName = "Smith", JobTitle = "Consultant" },
                    new Profile { Id = 3, FirstName = "Maisie", LastName = "Jones", JobTitle = "Project Manager" },
                    new Profile { Id = 4, FirstName = "Jack", LastName = "Simpson", JobTitle = "Engagement Officer" },
                    new Profile { Id = 5, FirstName = "Sadie", LastName = "Williams", JobTitle = "Finance Director" },
                    new Profile { Id = 6, FirstName = "Pete", LastName = "Jackson", JobTitle = "Developer" },
                    new Profile { Id = 7, FirstName = "Sinead", LastName = "O'Leary", JobTitle = "Consultant" }
                };
                context.Profile.AddRange(profiles);

                var posts = new List<Post>
                {
                    new Post { Content = exampleText, DateTimePosted = new DateTimeOffset(2020, 11, 1, 10, 0, 0, TimeSpan.Zero), AuthorId = 1 },
                    new Post { Content = exampleText, DateTimePosted = new DateTimeOffset(2020, 11, 1, 15, 0, 0, TimeSpan.Zero), AuthorId = 2 },
                    new Post { Content = "Shipped the first cut of the profile page. Author links from the feed make it much easier to see who said what.", DateTimePosted = new DateTimeOffset(2021, 2, 2, 9, 15, 0, TimeSpan.Zero), AuthorId = 1 },
                    new Post { Content = "Client workshop went well. We agreed to keep the homepage to ten posts and let people move back through older ones.", DateTimePosted = new DateTimeOffset(2021, 2, 3, 11, 40, 0, TimeSpan.Zero), AuthorId = 2 },
                    new Post { Content = "Sprint plan is up. News sidebar is in this sprint, authentication is explicitly out of scope.", DateTimePosted = new DateTimeOffset(2021, 2, 4, 8, 5, 0, TimeSpan.Zero), AuthorId = 3 },
                    new Post { Content = "Reminder: the engagement survey closes Friday. Please nudge your teams.", DateTimePosted = new DateTimeOffset(2021, 2, 5, 16, 20, 0, TimeSpan.Zero), AuthorId = 4 },
                    new Post { Content = "Quarterly numbers are drafted. Happy to walk anyone through the assumptions.", DateTimePosted = new DateTimeOffset(2021, 2, 8, 13, 0, 0, TimeSpan.Zero), AuthorId = 5 },
                    new Post { Content = "The in-memory database resets when the app stops, so don't treat local posts as permanent.", DateTimePosted = new DateTimeOffset(2021, 2, 9, 10, 30, 0, TimeSpan.Zero), AuthorId = 6 },
                    new Post { Content = "Wrote up notes from the consultant sync. Main risk is the news API token not being configured in each environment.", DateTimePosted = new DateTimeOffset(2021, 2, 10, 15, 45, 0, TimeSpan.Zero), AuthorId = 7 },
                    new Post { Content = "Pairing on the post query tomorrow morning if anyone wants to join.", DateTimePosted = new DateTimeOffset(2021, 2, 11, 9, 0, 0, TimeSpan.Zero), AuthorId = 1 },
                    new Post { Content = "Demo script: create a post, confirm it appears at the top, then open the author profile.", DateTimePosted = new DateTimeOffset(2021, 2, 12, 12, 10, 0, TimeSpan.Zero), AuthorId = 2 },
                    new Post { Content = "Moved the retrospective to Thursday so more of the delivery team can attend.", DateTimePosted = new DateTimeOffset(2021, 2, 15, 17, 5, 0, TimeSpan.Zero), AuthorId = 3 },
                    new Post { Content = "Office hours this afternoon for anyone stuck on the feed layout.", DateTimePosted = new DateTimeOffset(2021, 2, 16, 8, 50, 0, TimeSpan.Zero), AuthorId = 4 },
                    new Post { Content = "Budget holder approved the news API developer plan. Token stays in configuration, not in source.", DateTimePosted = new DateTimeOffset(2021, 2, 17, 14, 25, 0, TimeSpan.Zero), AuthorId = 5 }
                };

                context.Post.AddRange(posts);

                context.SaveChanges();
            }
        }
    }

    private static string exampleText = "Lorem Ipsum is simply dummy text of the printing and typesetting " +
        "industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an " +
        "unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived " +
        "not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged.";
}
