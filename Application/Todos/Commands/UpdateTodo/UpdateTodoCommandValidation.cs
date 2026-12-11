using Application.Todos.Commands.UpdateTodo;
using FluentValidation;

namespace Application.Todos.Commands.UpdateTodo;

public class UpdateTodoCommandValidation : AbstractValidator<UpdateTodoCommand>
{
    public UpdateTodoCommandValidation()
    {
        RuleFor(x=>x.Title).NotEmpty().WithMessage("The Title Can Not Be Empty");
    }
}