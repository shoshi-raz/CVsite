using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubService.Services
{
    public class PortfolioItemDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public IEnumerable<string> Languages { get; set; }
        public int StargazersCount { get; set; }
        public int PullRequestsCount { get; set; } // שינוי שם כדי שיהיה ברור יותר
        public string HtmlUrl { get; set; }
        public DateTimeOffset? LastCommit { get; set; }
    }
}
