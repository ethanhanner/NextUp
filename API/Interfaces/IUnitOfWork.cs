namespace API.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository UserRepository { get; }
        IGameRepository GameRepository { get; }
        IBacklogRepository BacklogRepository { get; }
        IReviewRepository ReviewRepository { get; }
        Task<bool> Save();
        bool HasChanges();
    }
}
