using FodboldApi.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Webside", policy =>
        policy.WithOrigins("http://localhost:5500", "http://127.0.0.1:5500")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Singleton betyder, at listen bevares mellem HTTP-kald.
if (builder.Configuration.GetValue<bool>("UseDatabase"))
{
    string databasePath = Path.Combine(builder.Environment.ContentRootPath, "players.db");
    builder.Services.AddSingleton<IPlayersRepository>(
        new PlayersDbRepository($"Data Source={databasePath}"));
}
else
{
    builder.Services.AddSingleton<IPlayersRepository, PlayersRepository>();
}

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseCors();
app.MapControllers();
app.Run();
