using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages
{
    // Frisørsiden - kun for brugere logget ind som frisør
    public class FrisoerModel : MedarbejderPageModel
    {
        private readonly UserRepository _userRepository;

        public FrisoerModel(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public LoginUser? Frisoer { get; private set; }

        public IActionResult OnGet()
        {
            IActionResult? ingenAdgang = KontrollerAdgang(LoginModel.RolleFrisoer);
            if (ingenAdgang != null)
            {
                return ingenAdgang;
            }

            int id = HttpContext.Session.GetInt32(LoginModel.SessionMedarbejderId)!.Value;
            Frisoer = _userRepository.GetById(id);
            return Page();
        }
    }
}
