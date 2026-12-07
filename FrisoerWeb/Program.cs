using KlasseLib;
using KlasseLib.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Hent connection string fra appsettings.json
string connectionString =
    builder.Configuration.GetConnectionString("FrisoerConnection")
    ?? throw new InvalidOperationException(
        "Connection string blev ikke fundet.");

// Registrer databaseforbindelsen
builder.Services.AddSingleton(
    new DatabaseConnection(connectionString));


// Razor Pages
builder.Services.AddRazorPages();

// Repositories
builder.Services.AddScoped<UserRepository>();

builder.Services.AddSingleton<BehandlingRepository>();
builder.Services.AddSingleton<BookingRepository>();
builder.Services.AddSingleton<HaarproduktRepository>();
builder.Services.AddSingleton<SalonRepository>();

// Session
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Opret applikationen ÉN gang
var app = builder.Build();

// Opret testbrugerne i SQL-databasen
using (var scope = app.Services.CreateScope())
{
    var userRepository =
        scope.ServiceProvider.GetRequiredService<UserRepository>();

    userRepository.OpretTestbrugere();
}

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Viser den danske fejlside, fx når en side ikke findes
app.UseStatusCodePagesWithReExecute("/Error");

app.UseHttpsRedirection();

// Dansk sprog
app.UseRequestLocalization("da-DK");

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages().WithStaticAssets();

app.Run();
