using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // Viser alle salonens kunder. Kun admin kan bruge siden
    public class KunderModel : MedarbejderPageModel
    {
        private readonly UserRepository _userRepository;

        public KunderModel(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public List<LoginUser> Kunder { get; private set; } = new List<LoginUser>();

        public IActionResult OnGet()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            Kunder = _userRepository.GetByRolle(LoginModel.RolleKunde);
            return Page();
        }
    }
}
