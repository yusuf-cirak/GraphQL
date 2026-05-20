using GraphQL.API.Domain;
using GraphQL.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.API.Application.UseCases.Instructors.DataLoaders;

public sealed class InstructorDataLoader(
    IBatchScheduler batchScheduler,
    DataLoaderOptions options,
    [Service] AppDbContext dbContext)
    : BatchDataLoader<Guid, InstructorDto>(batchScheduler, options)
{
    protected override async Task<IReadOnlyDictionary<Guid, InstructorDto>> LoadBatchAsync(IReadOnlyList<Guid> keys,
        CancellationToken cancellationToken)
    {
        var instructors = await dbContext.Instructors
            .Where(i => EF.Parameter(keys).Contains(i.Id))
            .Select(i => new InstructorDto(i.Id, i.Name, i.Email, i.PhoneNumber))
            .ToDictionaryAsync(i => i.Id, cancellationToken);

        return instructors;
    }
}