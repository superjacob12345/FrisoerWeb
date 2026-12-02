using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // User story 26: Som salonejer vil jeg gerne kunne oprette, ændre og slette produkter.
    // Denne side spørger "Er du sikker?" før produktet slettes
    public class SletProduktModel : MedarbejderPageModel
    {
        private readonly HaarproduktRepository _produktRepository;

        // Får repository fra Program.cs
        public SletProduktModel(HaarproduktRepository produktRepository)
        {
            _produktRepository = produktRepository;
        }

        // Det produkt der skal slettes, så det kan vises på siden
        public Haarprodukter? Produkt { get; private set; }

        // Viser siden med "Er du sikker?"
        public IActionResult OnGet(int id)
        {
            // Sender brugeren til login hvis det ikke er admin
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            Produkt = _produktRepository.GetById(id);
            if (Produkt == null)
            {
                return NotFound();
            }

            return Page();
        }

        // Admin har trykket på Ja, slet
        public IActionResult OnPost(int id)
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // Husker navnet så det kan vises i beskeden bagefter
            Haarprodukter? produkt = _produktRepository.GetById(id);
            if (produkt == null)
            {
                return NotFound();
            }

            _produktRepository.Delete(id);

            // Sender admin til siden med produkter, hvor produktet nu er væk
            TempData["Besked"] = $"{produkt.ProduktNavn} er slettet.";
            return RedirectToPage("/HaarProdukter");
        }
    }
}
