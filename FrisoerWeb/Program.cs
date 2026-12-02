using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorPages();

// Repository med bookinger
// Testbookinger i dag og i morgen, så frisør- og adminsiderne har noget at vise
builder.Services.AddSingleton(_ =>
{
    BookingRepository bookinger = new BookingRepository();
    DateTime iDag = DateTime.Today;

    // Kunde 4 (Karen) hos Dorthe (1), Mikkel (2) og Maaz (3)
    bookinger.Book(4, 1, 2, iDag.AddHours(10), iDag.AddHours(11));
    bookinger.Book(4, 1, 4, iDag.AddHours(13), iDag.AddHours(14).AddMinutes(30));
    bookinger.Book(4, 2, 1, iDag.AddHours(9), iDag.AddHours(9).AddMinutes(30));
    bookinger.Book(4, 3, 3, iDag.AddDays(1).AddHours(11), iDag.AddDays(1).AddHours(11).AddMinutes(30));
    return bookinger;
});

// US-6: Repository med brugere og testfrisører med ekspertise

builder.Services.AddSingleton(_ =>
{
    UserRepository users = new UserRepository();

    var hasher = new PasswordHasher<LoginUser>();

    // Dorthe har adgang til både frisør og administration
    LoginUser dorthe = new LoginUser(
        1, "11111111", "Dorthe",
        "dorthe@frisoer.dk", "", "Frisoer",
        "Dameklip og farvning");

    dorthe.erFrisoer = true;
    dorthe.erAdmin = true;
    dorthe.password = hasher.HashPassword(dorthe, "Frisoer123!");
    users.Add(dorthe);

    // Mikkel har kun adgang til frisørdelen
    LoginUser mikkel = new LoginUser(
        2, "22222222", "Mikkel",
        "mikkel@frisoer.dk", "", "Frisoer",
        "Herreklip og skæg");

    mikkel.erFrisoer = true;
    mikkel.password = hasher.HashPassword(mikkel, "Frisoer123!");
    users.Add(mikkel);

    // Maaz har kun adgang til frisørdelen
    LoginUser maaz = new LoginUser(
        3, "33333333", "Maaz",
        "Maaz@frisoer.dk", "", "Frisoer",
        "Striber og hårkur");

    maaz.erFrisoer = true;
    maaz.password = hasher.HashPassword(maaz, "Frisoer123!");
    users.Add(maaz);

    // Testkunde
    LoginUser kunde = new LoginUser(
        4, "44444444", "Karen Jensen",
        "kunde@test.dk", "", "Kunde", "");

    kunde.password = hasher.HashPassword(kunde, "Kunde123!");
    users.Add(kunde);

    return users;
});


// Repository med behandlinger og testdata
builder.Services.AddSingleton(_ =>
{
    BehandlingRepository behandlinger = new BehandlingRepository();
    behandlinger.Add(new Behandling(1, "Herreklip", 250, 30));
    behandlinger.Add(new Behandling(2, "Dameklip", 450, 60));
    behandlinger.Add(new Behandling(3, "Børneklip", 200, 30));
    behandlinger.Add(new Behandling(4, "Farvning", 800, 90));
    return behandlinger;
});

// US-26: Repository med hårprodukter og testdata
builder.Services.AddSingleton(_ =>
{
    HaarproduktRepository produkter = new HaarproduktRepository();
    produkter.Add(new Haarprodukter(1, "Shampoo", "Skånsom shampoo, der renser håret og efterlader det friskt.", 149, 10, "/images/Shampoo.jpg"));
    produkter.Add(new Haarprodukter(2, "Conditioner", "Giver håret fugt, pleje og gør det lettere at rede ud.", 159, 10, "/images/balsam.jpg"));
    produkter.Add(new Haarprodukter(3, "Hårvoks", "Giver hold og mulighed for at forme frisuren.", 129, 10, "/images/voks.jpg"));
    produkter.Add(new Haarprodukter(4, "Hårolie", "Plejer håret og giver en blød og glansfuld finish.", 179, 10, "/images/olie.jpg"));
    return produkter;
});

// US-8: Salonens informationer
builder.Services.AddSingleton(_ =>
{
    Salon salon = new Salon("Byvej 4, 3600 Frederikssund", "60 60 84 63");
    salon.Aabningstider.Add(new Aabningstid("Mandag", "09–17"));
    salon.Aabningstider.Add(new Aabningstid("Tirsdag", "09–19"));
    salon.Aabningstider.Add(new Aabningstid("Onsdag", "09–17"));
    salon.Aabningstider.Add(new Aabningstid("Torsdag", "09–19"));
    salon.Aabningstider.Add(new Aabningstid("Fredag", "09–15"));
    salon.Aabningstider.Add(new Aabningstid("Lørdag", "Lukket"));
    salon.Aabningstider.Add(new Aabningstid("Søndag", "Lukket"));
    return salon;
});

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
