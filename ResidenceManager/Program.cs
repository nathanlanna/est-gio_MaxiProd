using Microsoft.EntityFrameworkCore;
using ResidenceManager.Data;
//using ResidenceManager.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // Necessário para expor os endpoints
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
        policy.WithOrigins("http://localhost:5173") // Domínio do frontend
              .AllowAnyHeader()
              .AllowAnyMethod());
});
//Instanciando as classes Services
//builder.Services.AddScoped<TransacaoService>();

//Consifgurando a conexão com o Banco de dados
var connectionString = builder.Configuration.GetConnectionString("AppDbConnectionString");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

var app = builder.Build();

app.MapControllers();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    app.UseSwagger();
    app.UseSwaggerUI(); 

}
app.UseCors("PermitirFrontend");
app.UseAuthorization();
app.UseHttpsRedirection();


app.Run();
