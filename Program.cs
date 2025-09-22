using AlfrescoApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddSingleton(new AlfrescoService(
    "http://localhost:8080",
    "admin",
    "admin"
));

builder.Services.AddControllers();

// ➕ Ajouter Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapControllers();

// ➕ Activer Swagger UI en développement
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();
