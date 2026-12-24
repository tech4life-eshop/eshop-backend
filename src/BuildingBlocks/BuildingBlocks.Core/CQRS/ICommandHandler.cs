namespace BuildingBlocks.Core.CQRS;

public interface ICommandHandler<in TCommand> : ICommandHandler<TCommand, Unit> where TCommand : ICommand<Unit>;

public interface ICommandHandler<in TCommand, TResponse> : IWolverineHandler
    where TCommand : ICommand<TResponse> where TResponse : notnull
{
    Task<TResponse> Handle(TCommand command, CancellationToken cancellationToken);
}