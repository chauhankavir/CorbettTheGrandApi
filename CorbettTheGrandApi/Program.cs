// Program.cs
using CorbettTheGrandApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});
builder.Services.AddScoped<SqlService>();
builder.Services.AddScoped(typeof(ISqlConnectionFactory<>), typeof(SqlConnectionFactory<>));
builder.Services.AddScoped<UserSqlService>();
builder.Services.AddScoped<RoomSqlService>();
builder.Services.AddScoped<PriceDetailsSqlService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();
app.Run();