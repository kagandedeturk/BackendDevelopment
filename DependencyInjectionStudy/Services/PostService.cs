using DependencyInjectionStudy.Models;

namespace DependencyInjectionStudy.Services
{
    public class PostService : IPostService
    {
        private readonly static List<Post> AllPosts = new();

        public Task CreatePost(Post newPost)
        {
            AllPosts.Add(newPost);
            return Task.CompletedTask;
        }
        public Task<List<Post>> GetPosts()
        {
            return Task.FromResult(AllPosts);
        }
        public Task<Post?> GetPost(int id)
        {
            var post = AllPosts.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(post);
        }
        public Task DeletePost(int id)
        {
            var post = AllPosts.FirstOrDefault(x => x.Id == id);
            if (post != null)
            {
                AllPosts.Remove(post);
            }
            return Task.CompletedTask;
        }
        public Task<Post?> UpdatePost(int id, Post updatedPost)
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