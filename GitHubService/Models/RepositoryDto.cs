using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubService.Models
{
    public class RepositoryDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Language { get; set; }

        public DateTimeOffset LastCommitDate { get; set; }

        public int StarsCount { get; set; }

        public int PullRequestsCount { get; set; }

        public string HtmlUrl { get; set; }

        public List<string> Languages { get; set; } = new List<string>();
    }
}
