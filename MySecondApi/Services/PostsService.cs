using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MySecondApi.Models;

namespace MySecondApi.Services
{
    public class PostsService
    {
        private readonly static List<Post> AllPosts = new();

        public Task CreatePost(Post newPost)
        {
            AllPosts.Add(newPost);
            return Task.CompletedTask;
        }
        public Task<List<Post>> getPosts()
        {
            return Task.FromResult(AllPosts);
        }
        public Task<Post?> getPost(int id)
        {
            var post = AllPosts.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(post);
        }
        public Task deletePost(int id)
        {
            var post = AllPosts.FirstOrDefault(x => x.Id == id);
            if (post != null)
            {
                AllPosts.Remove(post);
            }
            return Task.CompletedTask;
        }
        public Task<Post?> updatePost(int id, Post updatedPost)
        {
            var post = AllPosts.FirstOrDefault(x => x.Id == id);
            if (post != null)
            {
                post.Id = updatedPost.Id;
                post.Title = updatedPost.Title;
                post.UserId = updatedPost.UserId;
                post.Body = updatedPost.Body;
            }
            return Task.FromResult(post);
        }
    }
}