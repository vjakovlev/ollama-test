using AICodeReviewer.Models;
using AICodeReviewer.Services;
using Microsoft.AspNetCore.Mvc;

namespace AICodeReviewer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly CodeReviewService _reviewService;
        private readonly GitService _gitService;

        public ReviewController(CodeReviewService reviewService, GitService gitService)
        {
            _reviewService = reviewService;
            _gitService = gitService;
        }

        [HttpPost]
        public async Task<IActionResult> ReviewRepo([FromBody] ReviewRequest request)
        {
            var clonedPath = _gitService.CloneRepository(request.GitHubRepoUrl);
            var results = await _reviewService.ReviewDirectoryAsync(clonedPath);

            return Ok(results);
        }
    }
}
