using RoutingStudy.Models;

namespace RoutingStudy.Services
{
    public class PostService : IPostService
    {
        private static readonly List<Post> all_posts = new()
        {
            new Post {Id=1, UserId=1, Title="Post 1", Body="Post 1 Content", IsPublished=true},
            new Post {Id=2, UserId=1, Title="Post 2", Body="Post 2 Content", IsPublished=false},
            new Post {Id=3, UserId=1, Title="Post 3", Body="Post 3 Content", IsPublished=false}
        };
        public Task CreatePost(Post item)
        {
            item.Id = all_posts.Max(x => x.Id) + 1;
            item.IsPublished = true;
            all_posts.Add(item);
            return Task.CompletedTask;
        }
        public Task<List<Post>> GetPosts()
        {
            return Task.FromResult(all_posts);
        }
        public Task<Post?> GetPost(int id)
        {
            return Task.FromResult(all_posts.FirstOrDefault(x => x.Id == id));
        }

        public Task<Post?> UpdatePost(int id, Post item)
        {
            var post = all_posts.FirstOrDefault(x => x.Id == id);
            if (post != null)
            {
                post.Title = item.Title;
                post.Body = item.Body;
                post.UserId = item.UserId;
            }
            return Task.FromResult(post);
        }
        public Task DeletePost(int id)
        {
            var post = all_posts.FirstOrDefault(x => x.Id == id);
            if (post != null)
            {
                all_posts.Remove(post);
            }
            return Task.CompletedTask;
        }
        public Task<Post?> PublishPost(int id)
        {
            var post = all_posts.FirstOrDefault(x => x.Id == id);
            if (post != null)
            {
                post.IsPublished = true;
            }
            return Task.FromResult(post);
        }
        public Task<Post?> UnpublishPost(int id)
        {
            var post = all_posts.FirstOrDefault(x => x.Id == id);
            if (post != null)
            {
                post.IsPublished = false;
            }
            return Task.FromResult(post);
        }

        public Task<List<Post>> GetPostsByUserId(int userId)
        {
            var posts = all_posts.Where(x => x.UserId == userId).ToList();
            return Task.FromResult(posts);
        }
        public Task<List<Post>> SearchPosts(string keyword)
        {
            var posts = all_posts.Where(x => x.Title.Contains(keyword)).ToList();
            return Task.FromResult(posts);
        }
        public Task<List<Post>> GetPosts(int pageIndex, int pageSize)
        {
            var posts = all_posts.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult(posts);
        }
    }
}