namespace BuildingBlocks.Core.CQRS;

/// <summary>Marker for a command that returns no data. Dispatched in-process through Wolverine's IMessageBus.</summary>
public interface ICommand : ICommand<Unit>;

/// <summary>Marker for a command that returns <typeparamref name="TResponse"/>.</summary>
public interface ICommand<out TResponse>;