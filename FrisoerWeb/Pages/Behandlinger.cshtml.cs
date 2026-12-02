using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // US-5: Som kunde vil jeg gerne se behandlinger med pris og varighed.
    // Siden kan ses uden login, derfor arver den fra PageModel og ikke KundePageModels.
    public class BehandlingerModel : PageModel
    {
        private readonly BehandlingRepository _behandlingRepository;

        public BehandlingerModel(BehandlingRepository behandlingRepository)
        {
            _behandlingRepository = behandlingRepository;
        }

        // private set gør, at kun denne klasse kan erstatte hele listen.
        // Andre klasser kan stadig læse listen og ændre dens indhold,
        // fx ændre en behandling fra børneklipning til herreklipning.
        public List<Behandling> Behandlinger { get; private set; } = new List<Behandling>();

        // Er brugeren logget ind som admin, så vises knappen Ændr
        public bool ErAdmin
        {
            get { return HttpContext.Session.GetString(LoginModel.SessionRolle) == LoginModel.RolleAdmin; }
        }

        public void OnGet()
        {
            Behandlinger = _behandlingRepository.GetAll();
        }
    }
}
