using KlasseLib;
using KlasseLib.Repositories;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorPages();

// Repositories og salonens oplysninger.
// Der findes kun ét objekt af hver i hele appen (Singleton), så alle brugere ser de samme data.
// Testdataene ligger i constructorerne.
builder.Services.AddSingleton<UserRepository>();
builder.Services.AddSingleton<BehandlingRepository>();
builder.Services.AddSingleton<BookingRepository>();
builder.Services.AddSingleton<HaarproduktRepository>();
builder.Services.AddSingleton<Salon>();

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
