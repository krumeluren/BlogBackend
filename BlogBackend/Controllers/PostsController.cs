using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs;
using Services;
using System.Security.Claims;

namespace BlogApi.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase {
        private readonly BlogService _blogService;

        public PostsController (BlogService blogService) {
            _blogService = blogService;
        }

        [HttpGet]
        public async Task<IActionResult> Search (
            [FromQuery] string? title,
            [FromQuery] string? category,
            [FromQuery] bool exactCategoryMatch) {

            var posts = await _blogService.SearchPostsAsync(title, category, exactCategoryMatch);
            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById (int id) {
            var post = await _blogService.GetPostByIdAsync(id);
            if(post == null)
                return NotFound();
            return Ok(post);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create (CreatePostDto dto) {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var post = await _blogService.CreatePostAsync(userId, dto);
            return CreatedAtAction(nameof(GetById), new { id = post.Id }, post);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update (int id, UpdatePostDto dto) {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var success = await _blogService.UpdatePostAsync(userId, id, dto);
            if(!success)
                return StatusCode(403, "Not allowed or post not found.");
            return Ok("Post updated");
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (int id) {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var success = await _blogService.DeletePostAsync(userId, id);
            if(!success)
                return StatusCode(403, "Not allowed or post not found.");
            return Ok("Post deleted");
        }

        [Authorize]
        [HttpPost("{id}/comments")]
        public async Task<IActionResult> AddComment (int id, [FromBody] CreateCommentDto dto) {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            try {
                var comment = await _blogService.AddCommentAsync(userId, id, dto.Text);
                return Ok(comment);
            } catch(KeyNotFoundException) { return NotFound("Post not found"); } catch(InvalidOperationException ex) { return BadRequest(ex.Message); }
        }
    }
}