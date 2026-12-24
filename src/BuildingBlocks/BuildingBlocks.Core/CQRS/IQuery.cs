namespace BuildingBlocks.Core.CQRS;

public interface IQuery<out TResponse> where TResponse : notnull;