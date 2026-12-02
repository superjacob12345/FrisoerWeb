using System.ComponentModel.DataAnnotations;
using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // User story 26: Som salonejer vil jeg gerne kunne oprette, ændre og slette produkter.
    // Denne side opretter et nyt produkt. Kun admin kan bruge siden
    public class OpretProduktModel : MedarbejderPageModel
    {
        private readonly HaarproduktRepository _produktRepository;

        // Får repository fra Program.cs
        public OpretProduktModel(HaarproduktRepository produktRepository)
        {
            _produktRepository = produktRepository;
        }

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

        // Viser den tomme formular
        public IActionResult OnGet()
        {
            // Sender brugeren til login hvis det ikke er admin
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            return Page();
        }

        // Admin har trykket på Opret produkt
        public IActionResult OnPost()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // Prisen skal være over 0
            if (Pris <= 0)
            {
                ModelState.AddModelError(nameof(Pris), "Prisen skal være over 0");
            }

            // Viser siden igen med fejlbeskeder hvis noget er forkert
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Laver produktet med det næste ledige id
            // Lager starter på 0, og nye produkter har ikke et billede
            Haarprodukter produkt = new Haarprodukter(
                _produktRepository.NaesteId(),
                Navn.Trim(),
                Beskrivelse.Trim(),
                Pris!.Value,
                0,
                "");

            _produktRepository.Add(produkt);

            // Sender admin til siden med produkter, hvor det nye kan ses
            TempData["Besked"] = $"{produkt.ProduktNavn} er oprettet.";
            return RedirectToPage("/HaarProdukter");
        }
    }
}
