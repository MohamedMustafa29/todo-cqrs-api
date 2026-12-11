using FluentValidation;

namespace Application.Todos.Commands.CreateTodo;

public class CreateTodoCommandValidation : AbstractValidator<CreateTodoCommand>
{
    public CreateTodoCommandValidation()
    {
        RuleFor(x=>x.Title).NotEmpty().WithMessage("The Title Can Not Be Empty");
    }
}