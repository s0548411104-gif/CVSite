using GitHubService.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Octokit;

namespace GitHubService
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _innerService;
        private readonly IMemoryCache _cache;
        private readonly GitHubClient _client;
        private readonly string _username; 

        private const string PortfolioCacheKey = "PortfolioKey";
        private const string LastActivityKey = "LastActivityKey";

        public CachedGitHubService(IGitHubService innerService, IMemoryCache cache, IOptions<GitHubOptions> options)
        {
            _innerService = innerService;
            _cache = cache;
            _username = options.Value.Username; 

            _client = new GitHubClient(new ProductHeaderValue("CVSiteApp"))
            {
                Credentials = new Credentials(options.Value.Token)
            };
        }

        public async Task<IEnumerable<RepositoryDto>> GetPortfolioAsync()
        {
            var events = await _client.Activity.Events.GetAllUserPerformed(_username);
            var latestEventDate = events.FirstOrDefault()?.CreatedAt;

            if (_cache.TryGetValue(PortfolioCacheKey, out IEnumerable<RepositoryDto> portfolio))
            {
                _cache.TryGetValue(LastActivityKey, out DateTimeOffset? cachedActivityDate);

                if (latestEventDate <= cachedActivityDate)
                {
                    return portfolio;
                }
            }

            portfolio = await _innerService.GetPortfolioAsync();

            _cache.Set(PortfolioCacheKey, portfolio, TimeSpan.FromHours(1));
            _cache.Set(LastActivityKey, latestEventDate);

            return portfolio;
        }

        public Task<IReadOnlyList<Repository>> SearchRepositoriesAsync(string repoName, Language? language, string user)
        {
            return _innerService.SearchRepositoriesAsync(repoName, language, user);
        }
    }
}