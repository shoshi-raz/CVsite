using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubService.Services
{
    public interface IPortfolioService
    {
        Task<IEnumerable<PortfolioItemDto>> GetPortfolioAsync();
        Task<IEnumerable<PortfolioItemDto>> SearchRepositoriesAsync(
            string repoName = null,
            string language = null,
            string username = null);
    }
}

