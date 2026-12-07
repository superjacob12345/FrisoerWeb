using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // User story 25: Som salonejer vil jeg gerne kunne oprette, ændre og slette frisører.
    // Denne side spørger "Er du sikker?" før frisøren slettes
    public class SletFrisoerModel : MedarbejderPageModel
    {
        private readonly UserRepository _userRepository;
        private readonly BookingRepository _bookingRepository;

        // Får repository fra Program.cs
        public SletFrisoerModel(UserRepository userRepository, BookingRepository bookingRepository)
        {
            _userRepository = userRepository;
            _bookingRepository = bookingRepository;
        }

        // Den frisør der skal slettes, så den kan vises på siden
        public LoginUser? Frisoer { get; private set; }

        // Har frisøren bookinger, kan frisøren ikke slettes
        public bool HarBookinger { get; private set; }

        // Viser siden med "Er du sikker?"
        public IActionResult OnGet(int id)
        {
            // Sender brugeren til login hvis det ikke er admin
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            Frisoer = _userRepository.GetFrisoer(id);
            if (Frisoer == null)
            {
                return NotFound();
            }

            HarBookinger = _bookingRepository.FrisoerHarBookinger(id);
            return Page();
        }

        // Admin har trykket på Ja, slet
        public IActionResult OnPost(int id)
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            Frisoer = _userRepository.GetFrisoer(id);
            if (Frisoer == null)
            {
                return NotFound();
            }

            // En frisør som også er admin må ikke slettes, ellers kan ingen logge ind som admin
            if (Frisoer.erAdmin)
            {
                return Page();
            }

            // Databasen tillader ikke, at man sletter en frisør med bookinger
            HarBookinger = _bookingRepository.FrisoerHarBookinger(id);
            if (HarBookinger)
            {
                return Page();
            }

            _userRepository.Delete(id);

            // Sender admin til listen, hvor frisøren nu er væk
            TempData["Besked"] = $"{Frisoer.name} er slettet.";
            return RedirectToPage("/Frisoerer");
        }
    }
}
