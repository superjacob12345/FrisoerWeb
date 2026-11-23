using System;

namespace KlasseLib.Repositories
{
    // Repository der holder styr på alle Behandling objekter (i hukommelsen)
    public class BehandlingRepository
    {
        private readonly List<Behandling> _items = new List<Behandling>();

        // Henter alle
        public List<Behandling> GetAll()
        {
            return new List<Behandling>(_items);
        }

        // Finder én ud fra id - returnerer null hvis den ikke findes
        public Behandling? GetById(int id)
        {
            return _items.Find(x => x.BehandlingId == id);
        }

        // Tilføjer en ny - kaster fejl hvis id allerede findes
        public void Add(Behandling item)
        {
            if (GetById(item.BehandlingId) != null)
            {
                throw new ArgumentException($"Der findes allerede en Behandling med id {item.BehandlingId}");
            }
            _items.Add(item);
        }

        // Opdaterer en eksisterende ud fra id - returnerer false hvis den ikke findes
        public bool Update(Behandling item)
        {
            int index = _items.FindIndex(x => x.BehandlingId == item.BehandlingId);
            if (index == -1)
            {
                return false;
            }
            _items[index] = item;
            return true;
        }

        // Sletter ud fra id - returnerer false hvis den ikke findes
        public bool Delete(int id)
        {
            return _items.RemoveAll(x => x.BehandlingId == id) > 0;
        }
    }
}
