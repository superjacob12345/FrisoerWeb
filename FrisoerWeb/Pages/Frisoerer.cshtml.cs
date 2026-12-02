using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // US-6: Som kunde vil jeg gerne se salonens frisører og deres ekspertise.
    // Siden kan ses uden login, derfor arver den fra PageModel og ikke KundePageModel.
    public class FrisoererModel : PageModel
    {
        private readonly UserRepository _userRepository;

        public FrisoererModel(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public List<LoginUser> Frisoerer { get; private set; } = new List<LoginUser>();

        // Er brugeren logget ind som admin, så vises knapperne Ændr og Slet
        public bool ErAdmin
        {
            get { return HttpContext.Session.GetString(LoginModel.SessionRolle) == LoginModel.RolleAdmin; }
        }

        public void OnGet()
        {
            // Kun brugere med rollen "Frisoer"
            Frisoerer = _userRepository.GetByRolle("Frisoer");
        }
    }
}
