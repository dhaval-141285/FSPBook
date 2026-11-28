using System;

namespace FSPBook.Models;

public class NewsHeadline
{
    public string Title { get; set; }
    public string Url { get; set; }
    public string Source { get; set; }
    public string Description { get; set; }
    public DateTimeOffset PublishedAt { get; set; }
}
