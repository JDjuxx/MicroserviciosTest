using WorkItems.DTO;
using WorkItems.Repository;
using WorkItems.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddSingleton<WorkItemRepository>();
builder.Services.AddScoped<WorkItemAssignmentService>();
// MI USERMANAGEMENT FUNCIONABA EN EL PUERTO 7199 SE DEBE CAMBIAR ESTE DATO PARA PRUEBAS O SI FALLA
builder.Services.AddHttpClient<UserDTO>(useraddress => {
    useraddress.BaseAddress = new Uri("https://localhost:7199/");
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

app.Run();
