using GraphQL.API.Domain;
using HotChocolate.Data.Filters;

namespace GraphQL.API.Application.UseCases.Courses.FilterTypes;

public sealed class CourseFilterType : FilterInputType<CourseDto>
{
    protected override void Configure(IFilterInputTypeDescriptor<CourseDto> descriptor)
    {
        descriptor.Ignore(c => c.Description);
        
        base.Configure(descriptor);
    }
}