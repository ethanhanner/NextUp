namespace NextUp.API.Interfaces
{
    public interface IUnitOfWork
    {
        IGameRepository GameRepository { get; }
        IUserRepository UserRepository { get; }
        Task<bool> Save();
        bool HasChanges();
    }
}
