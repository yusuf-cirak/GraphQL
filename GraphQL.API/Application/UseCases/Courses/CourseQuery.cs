using GraphQL.API.Application.UseCases.Courses.FilterTypes;
using GraphQL.API.Application.UseCases.Courses.Sorters;
using GraphQL.API.Domain;
using GraphQL.API.Infrastructure.Persistence;
using HotChocolate.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GraphQL.API.Application.UseCases.Courses;
[QueryType]
public sealed class CourseQuery
{
    [Authorize]
    [UsePaging(AllowBackwardPagination = true, IncludeTotalCount = true)]
    [UseProjection]
    [UseFiltering(typeof(CourseFilterType))]
    [UseSorting(typeof(CourseSortType))]
    public IQueryable<CourseDto> GetCourses([Service] AppDbContext ctx)
    {
        return ctx.Courses
        .Select(c => new CourseDto()
        {
            Description = c.Description,
            Id = c.Id,
            Title = c.Title,
            InstructorId = c.InstructorId
        });
    }
    
    [UsePaging(AllowBackwardPagination = true, IncludeTotalCount = true,DefaultPageSize = 50,MaxPageSize = 100)]
    public IAsyncEnumerable<CourseDto> GetOffsetCourses([Service] AppDbContext ctx)
    {
        return ctx.Courses
            .Select(c => new CourseDto()
            {
                Description = c.Description,
                Id = c.Id,
                Title = c.Title,
                InstructorId = c.InstructorId
            })
            .AsAsyncEnumerable();
    }

    public Course GetCourseById(Guid id, [Service] AppDbContext ctx)
    {
        return ctx.Courses.Find(id);
    }
}