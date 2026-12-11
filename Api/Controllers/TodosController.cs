using Api.Requests;
using Application.Todos.Commands.CreateTodo;
using Application.Todos.Commands.DeleteTodo;
using Application.Todos.Commands.UpdateTodo;
using Application.Todos.Queries.GetTodoByID;
using Application.Todos.Queries.GetTodos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/todos")]
public class TodosController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetTodos()
    {
        var results = await mediator.Send(new GetTodosQuery());

        return Ok(results);
    }

    [HttpGet("{todoId:guid}", Name = "GetTodoByID")]
    public async Task<IActionResult> GetTodo(Guid todoId)
    {
        var results = await mediator.Send(new GetTodoByIdQuery(todoId));

        return results is null ? NotFound() : Ok(results);
    }

    [HttpPost()]
    public async Task<IActionResult> Post(CreateTodoRequests requests)
    {
        var Commands = new CreateTodoCommand(requests.Title);

        var todoID = await mediator.Send(Commands);

        return CreatedAtRoute("GetTodoByID", new { todoID }, null);
    }

    [HttpPut("{todoId:guid}")]
    public async Task<IActionResult> Put(Guid todoId, UpdateTodoRequests requests)
    {

        var Commands = new UpdateTodoCommand(todoId, requests.Title, requests.Completed);

        await mediator.Send(Commands);

        return NoContent();
    }

    [HttpDelete("{todoId:guid}")]
    public async Task<IActionResult> Delete(Guid todoId)
    {

        var Commands = new DeleteTodoCommand(todoId);

        await mediator.Send(Commands);

        return NoContent();
    }





}