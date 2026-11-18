using System;

namespace KlasseLib.Repositories
{
    // Repository der holder styr på alle LoginKunde-objekter (i hukommelsen)
    public class KundeRepository
    {
        private readonly List<LoginKunde> _items = new List<LoginKunde>();

        // Henter alle
        public List<LoginKunde> GetAll()
        {
            return new List<LoginKunde>(_items);
        }

        // Finder én ud fra id - returnerer null hvis den ikke findes
        public LoginKunde? GetById(int id)
        {
            return _items.Find(x => x.kundeId == id);
        }

        // Tilføjer en ny - kaster fejl hvis id allerede findes
        public void Add(LoginKunde item)
        {
            if (GetById(item.kundeId) != null)
            {
                throw new ArgumentException($"Der findes allerede en LoginKunde med id {item.kundeId}");
            }
            _items.Add(item);
        }

        // Opdaterer en eksisterende ud fra id - returnerer false hvis den ikke findes
        public bool Update(LoginKunde item)
        {
            int index = _items.FindIndex(x => x.kundeId == item.kundeId);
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
            return _items.RemoveAll(x => x.kundeId == id) > 0;
        }
    }
}

