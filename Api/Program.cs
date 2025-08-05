using Application;
using Application.Query;
using Infra;
using MediatR;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Added
builder.Services.AddApplication().AddInfrastructure();
builder.Services.AddScoped<IEmpRepo, EmpRepo>();
var cs = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<EmpDbContext>(opt => opt.UseSqlServer(cs));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Application.Command.CreateEmp).Assembly));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//app.MapGet("/emp/{id:int}", async (IMediator mediator, int id) =>
//{
//    var getEmp = new GetEmpById { Id = id };
//    var emp = await mediator.Send(getEmp);
//    return emp is not null ? Results.Ok(emp) : Results.NotFound();
//});

app.Run();
