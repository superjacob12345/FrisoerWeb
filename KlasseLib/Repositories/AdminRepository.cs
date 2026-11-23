using System;
namespace KlasseLib.Repositories
{
    // Repository der holder styr på alle LoginAdmin-objekter (i hukommelsen)
    public class AdminRepository
    {
        private readonly List<LoginAdmin> _items = new List<LoginAdmin>();

        // Henter alle
        public List<LoginAdmin> GetAll()
        {
            return new List<LoginAdmin>(_items);
        }

        // Finder én ud fra id - returnerer null hvis den ikke findes
        public LoginAdmin? GetById(int id)
        {
            return _items.Find(x => x.AdminId == id);
        }

        // Tilføjer en ny - kaster fejl hvis id allerede findes
        public void Add(LoginAdmin item)
        {
            if (GetById(item.AdminId) != null)
            {
                throw new ArgumentException($"Der findes allerede en LoginAdmin med id {item.AdminId}");
            }
            _items.Add(item);
        }

        // Opdaterer en eksisterende ud fra id - returnerer false hvis den ikke findes
        public bool Update(LoginAdmin item)
        {
            int index = _items.FindIndex(x => x.AdminId == item.AdminId);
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
            return _items.RemoveAll(x => x.AdminId == id) > 0;
        }
    }
}
