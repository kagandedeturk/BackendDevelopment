using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DependencyInjectionStudy.Models;
using DependencyInjectionStudy.Services;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjectionStudy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;
        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpPost]
        public async Task<ActionResult<Post>> CreatePost(Post post)
        {
            await _postService.CreatePost(post);
            return Ok(post);
        }
        [HttpGet]
        public async Task<ActionResult<List<Post>>> GetPosts()
        {
            var posts = await _postService.GetPosts();
            return Ok(posts);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Post?>> GetPost(int id)
        {
            var post = await _postService.GetPost(id);
            if (post == null)
            {
                return NotFound();
            }
            return Ok(post);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePost(int id)
        {
            var post = await _postService.GetPost(id);
            if (post == null)
            {
                return BadRequest();
            }
            await _postService.DeletePost(id);
            return NoContent();
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Post?>> UpdatePost(int id, Post item)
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
    }
}