using CRUDWebAPIToDo.Data;
using CRUDWebAPIToDo.Repositories;
using CRUDWebAPIToDo.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add DB connection
builder.Services.AddDbContext<ToDoContext>(option =>
{
    //usando a string de conexao setada em appsettings
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Interfaces e suas classes
// Se tivesse mais coisas pra instanciar aqui, convem fazer uma classe estatica startup ou algo do tipo e chamar esses metodos
// exemplo: Startup.AddServicos(builder); -> passar o builder obviamente.

builder.Services.AddScoped<IToDoRepository, ToDoRepository>();
builder.Services.AddScoped<IToDoService, ToDoService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
