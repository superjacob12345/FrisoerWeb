using KlasseLib;
using KlasseLib.Repositories;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorPages();

// Ét fælles kunde-repository for hele applikationen (data ligger i hukommelsen)
builder.Services.AddSingleton<KundeRepository>();
builder.Services.AddSingleton<BookingRepository>();

// Frisører og behandlinger kunden kan vælge imellem, når der bookes
builder.Services.AddSingleton(_ =>
{
    FrisoerRepository frisoerer = new FrisoerRepository();
    frisoerer.Add(new LoginFrisoer(1, "11111111", "Dorthe", "dorthe@frisoer.dk", ""));
    frisoerer.Add(new LoginFrisoer(2, "22222222", "Mikkel", "mikkel@frisoer.dk", ""));
    frisoerer.Add(new LoginFrisoer(3, "33333333", "Sara", "sara@frisoer.dk", ""));
    return frisoerer;
});
builder.Services.AddSingleton(_ =>
{
    BehandlingRepository behandlinger = new BehandlingRepository();
    behandlinger.Add(new Behandling(1, "Herreklip", 250, 30));
    behandlinger.Add(new Behandling(2, "Dameklip", 450, 60));
    behandlinger.Add(new Behandling(3, "Børneklip", 200, 30));
    behandlinger.Add(new Behandling(4, "Farvning", 800, 90));
    return behandlinger;
});
builder.Services.AddSingleton<UserRepository>();

// Session bruges til at huske hvilken kunde der er logget ind
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Dansk sprog til datoer (fx "mandag 24. november")
app.UseRequestLocalization("da-DK");

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
