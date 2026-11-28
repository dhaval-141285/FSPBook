using System.Threading;
using System.Threading.Tasks;
using FSPBook.Models;

namespace FSPBook.Services;

public interface INewsFeed
{
    Task<NewsFeedResult> GetTechnologyHeadlinesAsync(CancellationToken cancellationToken = default);
}
