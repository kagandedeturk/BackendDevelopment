using Microsoft.AspNetCore.Mvc;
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

    }
}