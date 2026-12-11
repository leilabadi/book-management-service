using BookManagement.Api.Common;
using BookManagement.Api.Dtos;
using BookManagement.Api.Infrastructure;
using BookManagement.Api.Services;
using BookManagement.Api.Validations;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddSingleton<IBookRepository, BookRepository>();

builder.Services.AddScoped<IValidator<AddBookRequest>, BookValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();