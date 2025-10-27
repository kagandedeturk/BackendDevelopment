using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using RoutingStudy.Models;
using RoutingStudy.Services;

namespace RoutingStudy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly PostService _postService;

        public PostsController()
        {
            _postService = new PostService();
        }

        [HttpGet]
        public async Task<ActionResult<List<Post>>> GetPosts()
        {
            var posts = await _postService.GetPosts();
            return Ok(posts);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Post>> GetPost(int id)
        {
            var post = await _postService.GetPost(id);
            if (post == null)
            {
                return NotFound();
            }
            return Ok(post);
        }
        [HttpPost]
        public async Task<ActionResult> CreatePost(Post item)
        {
            await _postService.CreatePost(item);
            return NoContent();
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Post>> UpdatePost(int id, Post item)
        {
            if (id != item.Id)
            {
                return BadRequest();
            }
            var post = await _postService.UpdatePost(id, item);
            if (post == null)
            {
                return NotFound();
            }
            return Ok(post);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePost(int id)
        {
            await _postService.DeletePost(id);
            return NoContent();
        }

        [HttpPut("{id}/publish")]
        public async Task<ActionResult<Post>> PublishPost(int id)
        {
            var post = await _postService.PublishPost(id);

            if (post == null)
            {
                return NotFound();
            }

            return Ok(post);
        }

        [HttpPut("{id}/unpublish")]
        public async Task<ActionResult<Post>> UnpublishPost(int id)
        {
            var post = await _postService.UnpublishPost(id);

            if (post == null)
            {
                return NotFound();
            }

            return Ok(post);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<Post>>> GetPostsByUserId(int userId)
        {
            var posts = await _postService.GetPostsByUserId(userId);
            return Ok(posts);
        }

        [HttpGet("paged")] // api/paged?pageIndex=1&pageSize=5
        public async Task<ActionResult<List<Post>>> GetPosts([FromQuery] int pageIndex, [FromQuery] int pageSize)
        {
            var posts = await _postService.GetPosts(pageIndex, pageSize);
            return Ok(posts);
        }
        [HttpGet("search")]
        public async Task<ActionResult<List<Post>>> SearchPosts([FromQuery] string keyword)
        {
            var posts = await _postService.SearchPosts(keyword);
            return Ok(posts);
        }



    }
}