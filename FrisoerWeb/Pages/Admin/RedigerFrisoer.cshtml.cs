using System.ComponentModel.DataAnnotations;
using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // User story 25: Som salonejer vil jeg gerne kunne oprette, ændre og slette frisører.
    // Denne side ændrer en frisørs navn og ekspertise. Kun admin kan bruge siden
    public class RedigerFrisoerModel : MedarbejderPageModel
    {
        private readonly UserRepository _userRepository;

        // Får repository fra Program.cs
        public RedigerFrisoerModel(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Id på den frisør der ændres, kommer fra linket
        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        // Felterne i formularen
        [BindProperty]
        [Required(ErrorMessage = "Navn skal udfyldes")]
        public string Navn { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Ekspertise skal udfyldes")]
        public string Ekspertise { get; set; } = "";

        // Viser formularen udfyldt med de nuværende værdier
        public IActionResult OnGet()
        {
            // Sender brugeren til login hvis det ikke er admin
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // GetFrisoer giver null hvis brugeren ikke findes eller ikke er frisør
            LoginUser? frisoer = _userRepository.GetFrisoer(Id);
            if (frisoer == null)
            {
                return NotFound();
            }

            // Fylder felterne med de gamle værdier
            Navn = frisoer.name;
            Ekspertise = frisoer.ekspertise;

            return Page();
        }

        // Admin har trykket på Gem ændringer
        public IActionResult OnPost()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // Viser siden igen med fejlbeskeder hvis noget er forkert
            if (!ModelState.IsValid)
            {
                return Page();
            }

            LoginUser? frisoer = _userRepository.GetFrisoer(Id);
            if (frisoer == null)
            {
                return NotFound();
            }

            // Ændrer kun navn og ekspertise. E-mail og adgangskode er de samme
            frisoer.name = Navn.Trim();
            frisoer.ekspertise = Ekspertise.Trim();
            _userRepository.Update(frisoer);

            // Sender admin til listen, hvor ændringen kan ses
            TempData["Besked"] = $"{frisoer.name} er ændret.";
            return RedirectToPage("/Frisoerer");
        }
    }
}
