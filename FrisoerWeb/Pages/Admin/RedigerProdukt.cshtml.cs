using System.ComponentModel.DataAnnotations;
using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // User story 26: Som salonejer vil jeg gerne kunne oprette, ændre og slette produkter.
    // Denne side ændrer et produkts navn, beskrivelse og pris. Kun admin kan bruge siden
    public class RedigerProduktModel : MedarbejderPageModel
    {
        private readonly HaarproduktRepository _produktRepository;

        // Får repository fra Program.cs
        public RedigerProduktModel(HaarproduktRepository produktRepository)
        {
            _produktRepository = produktRepository;
        }

        // Id på det produkt der ændres, kommer fra linket
        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        // Felterne i formularen
        [BindProperty]
        [Required(ErrorMessage = "Navn skal udfyldes")]
        public string Navn { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Beskrivelse skal udfyldes")]
        public string Beskrivelse { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Pris skal udfyldes")]
        public int? Pris { get; set; }

        // Viser formularen udfyldt med de nuværende værdier
        public IActionResult OnGet()
        {
            // Sender brugeren til login hvis det ikke er admin
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // Finder produktet ud fra id
            Haarprodukter? produkt = _produktRepository.GetById(Id);
            if (produkt == null)
            {
                return NotFound();
            }

            // Fylder felterne med de gamle værdier
            Navn = produkt.ProduktNavn;
            Beskrivelse = produkt.Beskrivelse;
            Pris = produkt.ProduktPris;

            return Page();
        }

        // Admin har trykket på Gem ændringer
        public IActionResult OnPost()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // Samme regel som når man opretter et produkt
            if (Pris <= 0)
            {
                ModelState.AddModelError(nameof(Pris), "Prisen skal være over 0");
            }

            // Viser siden igen med fejlbeskeder hvis noget er forkert
            if (!ModelState.IsValid)
            {
                return Page();
            }

            Haarprodukter? produkt = _produktRepository.GetById(Id);
            if (produkt == null)
            {
                return NotFound();
            }

            // Ændrer navn, beskrivelse og pris. Lager og billede er de samme
            produkt.ProduktNavn = Navn.Trim();
            produkt.Beskrivelse = Beskrivelse.Trim();
            produkt.ProduktPris = Pris!.Value;
            _produktRepository.Update(produkt);

            // Sender admin til siden med produkter, hvor ændringen kan ses
            TempData["Besked"] = $"{produkt.ProduktNavn} er ændret.";
            return RedirectToPage("/HaarProdukter");
        }
    }
}
