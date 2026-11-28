using System;
using System.Collections.Generic;

namespace FSPBook.Models;

public class PagedPosts
{
    public PagedPosts(IReadOnlyList<PostListItem> items, int page, int pageSize, int totalCount)
    {
        Items = items ?? Array.Empty<PostListItem>();
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    public IReadOnlyList<PostListItem> Items { get; }
    public int Page { get; }
    public int PageSize { get; }
    public int TotalCount { get; }

    public int TotalPages => TotalCount == 0 ? 1 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
    public int FirstItemNumber => TotalCount == 0 || Items.Count == 0 ? 0 : ((Page - 1) * PageSize) + 1;
    public int LastItemNumber => FirstItemNumber == 0 ? 0 : FirstItemNumber + Items.Count - 1;
}
