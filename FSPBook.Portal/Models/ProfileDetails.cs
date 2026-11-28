using System.Collections.Generic;

namespace FSPBook.Models;

public class ProfileDetails
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string JobTitle { get; set; }
    public IReadOnlyList<PostListItem> Posts { get; set; }
}
