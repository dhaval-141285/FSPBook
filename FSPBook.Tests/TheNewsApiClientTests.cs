using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FSPBook.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace FSPBook.Tests;

public class TheNewsApiClientTests
{
    [Fact]
    public async Task GetTechnologyHeadlinesAsync_RequestsFiveEnglishTechnologyArticles()
    {
        var handler = new RecordingHandler(@"{
            ""data"": [
                {
                    ""title"": ""Chip news"",
                    ""url"": ""https://example.com/chips"",
                    ""source"": ""example.com"",
                    ""description"": ""A short summary"",
                    ""published_at"": ""2026-11-27T13:27:37.000000Z""
                },
                {
                    ""title"": "" "",
                    ""url"": ""https://example.com/blank"",
                    ""source"": ""example.com""
                }
            ]
        }");
        var client = CreateClient(handler, "secret-token");

        var result = await client.GetTechnologyHeadlinesAsync();

        Assert.True(result.Succeeded);
        var headline = Assert.Single(result.Headlines);
        Assert.Equal("Chip news", headline.Title);
        Assert.Equal("https://example.com/chips", headline.Url);
        Assert.Equal("example.com", headline.Source);
        Assert.Contains("categories=tech", handler.RequestUri);
        Assert.Contains("language=en", handler.RequestUri);
        Assert.Contains("sort=published_at", handler.RequestUri);
        Assert.Contains("limit=5", handler.RequestUri);
        Assert.Contains("page=1", handler.RequestUri);
        Assert.Contains("api_token=secret-token", handler.RequestUri);
        Assert.Single(handler.RequestUris);
    }

    [Fact]
    public async Task GetTechnologyHeadlinesAsync_PagesWhenThePlanCapsEachResponseAtThree()
    {
        var handler = new RecordingHandler(
            (HttpStatusCode.UnprocessableEntity, @"{ ""error"": { ""code"": ""invalid_limit"", ""message"": ""The limit may not be greater than 3."" } }"),
            (HttpStatusCode.OK, PageJson(1, "One", "Two", "Three")),
            (HttpStatusCode.OK, PageJson(2, "Four", "Five")));
        var client = CreateClient(handler, "secret-token");

        var result = await client.GetTechnologyHeadlinesAsync();

        Assert.True(result.Succeeded);
        Assert.Equal(new[] { "One", "Two", "Three", "Four", "Five" }, result.Headlines.Select(headline => headline.Title).ToArray());
        Assert.Contains("limit=5", handler.RequestUris[0]);
        Assert.Contains("limit=3&page=1", handler.RequestUris[1]);
        Assert.Contains("limit=3&page=2", handler.RequestUris[2]);
    }

    [Fact]
    public async Task GetTechnologyHeadlinesAsync_DoesNotCallTheApiWhenTheTokenIsMissing()
    {
        var handler = new RecordingHandler("{}");
        var client = CreateClient(handler, "  ");

        var result = await client.GetTechnologyHeadlinesAsync();

        Assert.False(result.Succeeded);
        Assert.Empty(result.Headlines);
        Assert.Null(handler.RequestUri);
    }

    private static string PageJson(int page, params string[] titles)
    {
        var articles = string.Join(",", titles.Select((title, index) =>
            @"{ ""title"": """ + title + @""", ""url"": ""https://example.com/" + title.ToLowerInvariant() + @""", ""source"": ""example.com"", ""published_at"": ""2026-11-27T13:27:37.000000Z"" }"));

        return @"{
            ""meta"": { ""found"": 8, ""returned"": " + titles.Length + @", ""limit"": 3, ""page"": " + page + @" },
            ""data"": [" + articles + @"]
        }";
    }

    private static TheNewsApiClient CreateClient(HttpMessageHandler handler, string apiToken)
    {
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.thenewsapi.com/")
        };

        return new TheNewsApiClient(
            httpClient,
            Options.Create(new NewsApiOptions { ApiToken = apiToken }),
            NullLogger<TheNewsApiClient>.Instance);
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly Queue<(HttpStatusCode Status, string Body)> _responses;

        public RecordingHandler(string json)
            : this((HttpStatusCode.OK, json))
        {
        }

        public RecordingHandler(params (HttpStatusCode Status, string Body)[] responses)
        {
            _responses = new Queue<(HttpStatusCode, string)>(responses);
        }

        public List<string> RequestUris { get; } = new List<string>();

        public string RequestUri => RequestUris.Count == 0 ? null : RequestUris[RequestUris.Count - 1];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUris.Add(request.RequestUri.ToString());
            var response = _responses.Count > 0
                ? _responses.Dequeue()
                : (HttpStatusCode.OK, "{}");

            return Task.FromResult(new HttpResponseMessage(response.Status)
            {
                Content = new StringContent(response.Body)
            });
        }
    }
}
