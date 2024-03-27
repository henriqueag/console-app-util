using System.Globalization;
using FluentValidation;
using FluentValidation.Results;

namespace ConsoleAppUtil.Validation;

public class ValidationExecutable : IExecutable
{
    public string ComponentName => Constants.ComponentName.Validation;

    public Task ExecuteAsync()
    {
        var person = new Person { FullName = null };

        var validator = new PersonValidator();

        try
        {
            validator.ValidateAndThrow(person);
        }
        catch (ValidationException ex)
        {
            ex.Data["InstanceType"] = typeof(Person);
            Console.WriteLine(ex);
        }
        
        return Task.CompletedTask;
    }
}

public class Person
{
    public string? FullName { get; set; }
}

public class PersonValidator : AbstractValidator<Person>
{
    public PersonValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MinimumLength(4)
            .MaximumLength(128)
            ;
    }
}

public class BuildFailedException(Type type) : Exception;