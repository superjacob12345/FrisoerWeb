using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // Viser salonens hårprodukter. Siden kan ses uden login
    // User story 26: produkterne hentes fra repository, så admin kan ændre dem
    public class HaarProdukterModel : PageModel
    {
        private readonly HaarproduktRepository _produktRepository;

        // Får repository fra Program.cs
        public HaarProdukterModel(HaarproduktRepository produktRepository)
        {
            _produktRepository = produktRepository;
        }

        // Alle produkter der vises på siden
        public List<Haarprodukter> Produkter { get; private set; } = new List<Haarprodukter>();

        // Er brugeren logget ind som admin, så vises knapperne
        public bool ErAdmin
        {
            get { return HttpContext.Session.GetString(LoginModel.SessionRolle) == LoginModel.RolleAdmin; }
        }

        public void OnGet()
        {
            Produkter = _produktRepository.GetAll();
        }
    }
}
