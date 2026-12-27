namespace API.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository UserRepository { get; }
        IGameRepository GameRepository { get; }
        IBacklogRepository BacklogRepository { get; }
        Task<bool> Save();
        bool HasChanges();
    }
}
