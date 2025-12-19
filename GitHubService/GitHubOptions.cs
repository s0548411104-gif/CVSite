using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Octokit;
using Microsoft.Extensions.Options;
using GitHubService.Models;

namespace GitHubService
{
    public class GitHubOptions
    {
        public string Token { get; set; }
        public string Username { get; set; }
    }

    public interface IGitHubService
    {
        Task<IEnumerable<RepositoryDto>> GetPortfolioAsync();
        Task<IReadOnlyList<Repository>> SearchRepositoriesAsync(string repoName, Language? language, string user);
    }

    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly string _username;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _client = new GitHubClient(new ProductHeaderValue("CVSiteApp"));
            var tokenAuth = new Credentials(options.Value.Token);
            _client.Credentials = tokenAuth;
            _username = options.Value.Username;
        }

        public async Task<IEnumerable<RepositoryDto>> GetPortfolioAsync()
        {
            var repos = await _client.Repository.GetAllForUser(_username);

            var tasks = repos.Select(async repo =>
            {
                var pullRequests = await _client.PullRequest.GetAllForRepository(repo.Id);

                var languagesMap = await _client.Repository.GetAllLanguages(repo.Id);

                return new RepositoryDto
                {
                    Name = repo.Name,
                    Description = repo.Description,
                    HtmlUrl = repo.HtmlUrl,
                    StarsCount = repo.StargazersCount,
                    Language = repo.Language?.ToString(),
                    LastCommitDate = repo.PushedAt ?? repo.CreatedAt,
                    PullRequestsCount = pullRequests.Count,
                    Languages = languagesMap.Select(l => l.Name).ToList()
                };
            });

            var portfolio = await Task.WhenAll(tasks);

            return portfolio;
        }

        public async Task<IReadOnlyList<Repository>> SearchRepositoriesAsync(string repoName, Language? language, string user)
        {
            var request = new SearchRepositoriesRequest(repoName)
            {
                Language = language,
                User = user
            };
            var result = await _client.Search.SearchRepo(request);
            return result.Items;
        }
    }
}