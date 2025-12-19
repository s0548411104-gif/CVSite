using Microsoft.AspNetCore.Mvc;
using Octokit;
using GitHubService;
using GitHubService.Models; 

namespace CVSite.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase 
    {
        private readonly IGitHubService _gitHubService;

        public PortfolioController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RepositoryDto>>> Get()
        {
            var portfolio = await _gitHubService.GetPortfolioAsync();
            return Ok(portfolio);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Repository>>> Search(string? name, Language? language, string? user)
        {
            var results = await _gitHubService.SearchRepositoriesAsync(name ?? "", language, user ?? "");
            return Ok(results);
        }
    }
}