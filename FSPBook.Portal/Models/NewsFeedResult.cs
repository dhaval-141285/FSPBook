using System;
using System.Collections.Generic;

namespace FSPBook.Models;

public class NewsFeedResult
{
    private NewsFeedResult(IReadOnlyList<NewsHeadline> headlines, string error)
    {
        Headlines = headlines ?? Array.Empty<NewsHeadline>();
        Error = error;
    }

    public IReadOnlyList<NewsHeadline> Headlines { get; }
    public string Error { get; }
    public bool Succeeded => string.IsNullOrEmpty(Error);

    public static NewsFeedResult Ok(IReadOnlyList<NewsHeadline> headlines)
    {
        return new NewsFeedResult(headlines, null);
    }

    public static NewsFeedResult Failed(string error)
    {
        return new NewsFeedResult(Array.Empty<NewsHeadline>(), error);
    }
}
