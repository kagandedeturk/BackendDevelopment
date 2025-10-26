using DependencyInjectionStudy.Models;

namespace DependencyInjectionStudy.Services
{
    public interface IPostService
    {
        Task CreatePost(Post item);
        Task<Post?> GetPost(int id);
        Task<List<Post>> GetPosts();
        Task DeletePost(int id);
        Task<Post?> UpdatePost(int id, Post item);
    }
}