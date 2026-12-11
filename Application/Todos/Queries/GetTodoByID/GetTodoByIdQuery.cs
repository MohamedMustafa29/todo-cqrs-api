using Domain.Todos;
using MediatR;

namespace Application.Todos.Queries.GetTodoByID;

public sealed record GetTodoByIdQuery(Guid Id): IRequest<Todo?>;