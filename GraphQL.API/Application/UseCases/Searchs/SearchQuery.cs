using GraphQL.API.Infrastructure.Persistence;

namespace GraphQL.API.Application.UseCases.Searchs;

[QueryType]
public static class SearchQuery
{
    public static IEnumerable<ISearchResultType> SearchResult([Service] AppDbContext ctx, string term)
    {
        var courses = ctx.Courses
            .Where(c => c.Title.Contains(term))
            .Select(c => new CourseSearchResultType(c.Id, c.Title))
            .AsEnumerable()
            .Concat([new(Guid.NewGuid(), "Course 1")]);

        var instructors = ctx.Instructors
            .Where(i => i.Name.Contains(term))
            .Select(i => new InstructorSearchResultType(i.Id, i.Name))
            .AsEnumerable()
            .Concat([new(Guid.NewGuid(), "Instructor 1")]);

        return courses.Concat<ISearchResultType>(instructors);
    }
    
    public static IEnumerable<ISearchUnionType> UnionResult([Service] AppDbContext ctx, string term)
    {
        var courses = ctx.Courses
            .Where(c => c.Title.Contains(term))
            .Select(c => new CourseSearchResultType(c.Id, c.Title))
            .AsEnumerable()
            .Concat([new(Guid.NewGuid(), "Course 1")]);

        var instructors = ctx.Instructors
            .Where(i => i.Name.Contains(term))
            .Select(i => new InstructorSearchResultType(i.Id, i.Name))
            .AsEnumerable()
            .Concat([new(Guid.NewGuid(), "Instructor 1")]);

        return courses.Concat<ISearchUnionType>(instructors);
    }
}