using Octokit;
using GitHubService.Options;
using Microsoft.Extensions.Options;

namespace GitHubService.Services
{
    // משתמש ב-GitHubClientService במקום ליצור GitHubClient לבד
    public class PortfolioService : IPortfolioService
    {
        private readonly GitHubClient _client;
        private readonly string _username;

        // הזרקה של GitHubClientService
        public PortfolioService(GitHubClientService githubClientService)
        {
            _client = githubClientService.Client;
            _username = githubClientService.Username;
        }

        public async Task<IEnumerable<PortfolioItemDto>> GetPortfolioAsync()
        {
            var repos = await _client.Repository.GetAllForUser(_username);

            var list = new List<PortfolioItemDto>();

            foreach (var repo in repos)
            {
                var languages = await _client.Repository.GetAllLanguages(_username, repo.Name);

                var commits = await _client.Repository.Commit.GetAll(_username, repo.Name);
                var lastCommit = commits.FirstOrDefault()?.Commit?.Author?.Date;

                var pulls = await _client.PullRequest.GetAllForRepository(_username, repo.Name);

                list.Add(new PortfolioItemDto
                {
                    Name = repo.Name,
                    Description = repo.Description,
                    Languages = languages.Select(l => l.Name),
                    StargazersCount = repo.StargazersCount,
                    PullRequestsCount = pulls.Count,
                    HtmlUrl = repo.HtmlUrl,
                    LastCommit = lastCommit
                });
            }

            return list;
        }

        // בתוך PortfolioService.cs

        public async Task<IEnumerable<PortfolioItemDto>> SearchRepositoriesAsync(
     string repoName = null,
     string language = null,
     string username = null)
        {
            var query = new List<string>();

            if (!string.IsNullOrEmpty(repoName))
                query.Add(repoName);

            if (!string.IsNullOrEmpty(username))
                // מוסיף סינון לפי משתמש ישירות לשאילתה
                query.Add($"user:{username}");

            // יצירת אובייקט Request עם השאילתה שנבנתה
            var request = new SearchRepositoriesRequest(string.Join(" ", query));

            // טיפול בסינון שפה (חובה להשתמש ב-Language.From)
            //if (!string.IsNullOrEmpty(language))
            //{
            //    // המרה של המחרוזת לטיפוס Octokit.Language
            //    request.Language = new Octokit.Language(language);
            //}

            // הוספת סינון ברירת מחדל (אם נדרש)
            request.SortField = RepoSearchSort.Stars;

            // הפעל את החיפוש
            var result = await _client.Search.SearchRepo(request);
            // ממיר את התוצאות ל-DTO
            return result.Items.Select(repo => new PortfolioItemDto
            {
                Name = repo.Name,
                Description = repo.Description,
                HtmlUrl = repo.HtmlUrl,
                StargazersCount = repo.StargazersCount,
                // הנתונים האלה לא תמיד נשלפים בחיפוש בסיסי, נשאיר אותם עם ערך ברירת מחדל
                Languages = new List<string> { repo.Language },
                PullRequestsCount = 0,
                LastCommit = null
            }).ToList();
        }
    }
}
