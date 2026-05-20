using GraphQL.API.Domain;
using GraphQL.API.Infrastructure.Persistence;

namespace GraphQL.API.Application.UseCases.Instructors;

[QueryType]
public sealed class InstuctorQuery
{
    public IQueryable<Instructor> GetInstructors([Service] AppDbContext ctx)
    {
        return ctx.Instructors;
    }
}