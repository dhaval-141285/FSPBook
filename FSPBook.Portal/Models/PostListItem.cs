using System;

namespace FSPBook.Models;

public class PostListItem
{
    public int Id { get; set; }
    public string Content { get; set; }
    public DateTimeOffset DateTimePosted { get; set; }
    public int AuthorId { get; set; }
    public string AuthorName { get; set; }
}
