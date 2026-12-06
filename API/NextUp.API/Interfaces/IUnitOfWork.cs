namespace NextUp.API.Interfaces
{
    public interface IUnitOfWork
    {
        IGameRepository GameRepository { get; }
        IAgeRatingRepository AgeRatingRepository { get; }
        IUserRepository UserRepository { get; }
        Task<bool> Save();
        bool HasChanges();
    }
}
