namespace BuildingBlocks.Core.CQRS;

public interface IQueryHandler<in TQuery, TResponse> : IWolverineHandler
    where TQuery : IQuery<TResponse> where TResponse : notnull
{
    Task<TResponse> Handle(TQuery query, CancellationToken cancellationToken);
}