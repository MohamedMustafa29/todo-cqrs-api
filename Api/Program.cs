using Api.Exceptions;
using Application.Behaviors;
using Application.Common.Interface;
using FluentValidation;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddDbContext<AppDbContext>(options=>options.UseSqlite("Data Source = App.db"));

builder.Services.AddMediatR(options =>
{
   options.RegisterServicesFromAssemblies(typeof(Application.IAssemblyMarker).Assembly);
});

builder.Services.AddTransient(typeof(IPipelineBehavior<,>) , typeof(ValidationBehavior<,>));

builder.Services.AddValidatorsFromAssembly(typeof(Application.IAssemblyMarker).Assembly);

builder.Services.AddScoped<IAppDbContext,AppDbContext>();

builder.Services.AddControllers();


var app = builder.Build();

app.UseExceptionHandler();

app.MapControllers();



app.Run();
