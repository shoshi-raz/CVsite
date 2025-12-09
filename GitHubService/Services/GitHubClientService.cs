using Octokit;
using GitHubService.Options;
using Microsoft.Extensions.Options;

namespace GitHubService.Services
{
    public class GitHubClientService
    {
        protected readonly GitHubClient _client;
        protected readonly string _username;

        public GitHubClientService(IOptions<GitHubOptions> options)
        {
            var opt = options.Value;

            _username = opt.Username;
            Console.WriteLine("token: "+opt.Token+"user name: "+opt.Username);

            _client = new GitHubClient(new ProductHeaderValue("CVSite"))
            {
                Credentials = new Credentials(opt.Token)
            };
        }

        public GitHubClient Client => _client;
        public string Username => _username;
    }
}
