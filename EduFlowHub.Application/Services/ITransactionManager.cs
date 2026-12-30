namespace EduFlowHub.Application.Services
{
    public interface ITransactionManager
    {
        Task<IApplicationTransaction> BeginTransactionAsync();
    }

    public interface IApplicationTransaction : IAsyncDisposable
    {
        Task CommitAsync();
    }
}