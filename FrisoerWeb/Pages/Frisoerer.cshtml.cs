using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // US-6: Som kunde vil jeg gerne se salonens frisører og deres ekspertise.
    public class FrisoererModel : PageModel
    {
        // Repository med brugere
        private UserRepository _repo;

        // Listen som siden viser
        public List<LoginUser> Frisoerer { get; set; } = new List<LoginUser>();

        // Får repository fra Program.cs
        public FrisoererModel(UserRepository repo)
        {
            _repo = repo;
        }

        // Henter kun frisører når siden åbnes
        public void OnGet()
        {
            Frisoerer = _repo.GetFrisoerer();
        }
    }
}
