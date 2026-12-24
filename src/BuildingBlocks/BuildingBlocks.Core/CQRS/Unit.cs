namespace BuildingBlocks.Core.CQRS;

public readonly record struct Unit
{
    public static readonly Unit Value = new();
}