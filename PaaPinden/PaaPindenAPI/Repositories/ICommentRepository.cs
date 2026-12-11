using Shared.Models;

namespace PaaPindenAPI.Repositories
{
    public interface ICommentRepository
    {
        public Task CreateCommentAsync(Comment comment, string loggedUserId);

        public Task UpdateCommentAsync(Comment comment, string loggedUserId);

        public Task<List<Comment>> GetAllPostCommentsAsync(int id);

        public Task<Comment> GetCommentAsync(int id);

        public Task DeleteCommentAsync(int id, string loggedUserId);
    }
}
