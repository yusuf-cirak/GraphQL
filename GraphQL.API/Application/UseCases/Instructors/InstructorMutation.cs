using GraphQL.API.Domain;
using GraphQL.API.Infrastructure.Persistence;

namespace GraphQL.API.Application.UseCases.Instructors;

[MutationType]
public sealed class InstructorMutation
{
    public InstructorDto CreateInstructor(InstructorInputType input, [Service] AppDbContext ctx)
    {
        var instructor = new Instructor
        {
            Name = input.Name,
            Email = input.Email,
            PhoneNumber = input.PhoneNumber
        };

        ctx.Instructors.Add(instructor);
        ctx.SaveChanges();

        return new InstructorDto(instructor.Id, instructor.Name, instructor.Email, instructor.PhoneNumber);
    }
}