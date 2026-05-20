namespace GraphQL.API.Domain;

public abstract class Entity
{
    public Guid Id { get; init; } = Guid.NewGuid();
}