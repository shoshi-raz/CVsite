using GitHubService.Services;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        // יש להשתמש ב-Interface
        private readonly IPortfolioService _service;

        // מקבל IPortfolioService
        public PortfolioController(IPortfolioService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetPortfolio()
        {
            var data = await _service.GetPortfolioAsync();
            return Ok(data);
        }


        // בתוך PortfolioController.cs

        [HttpGet("search")]
        public async Task<IActionResult> SearchRepositories(
            [FromQuery] string repoName,
            [FromQuery] string language,
            [FromQuery] string username)
        {
            var data = await _service.SearchRepositoriesAsync(repoName, language, username);
            return Ok(data);
        }
    }
}
