namespace KlasseLib
{
    // En bruger i systemet: Kunde, Frisoer eller Admin
    public class LoginUser
    {
        // Private felter
        private int UserId;
        private string PhoneNumber;
        private string Name;
        private string Email;
        private string Password;
        private string Rolle;
        private string Ekspertise;

        // Constructor der sætter alle værdier
        public LoginUser(int userId, string phoneNumber, string name, string email, string password, string rolle, string ekspertise)
        {
            UserId = userId;
            PhoneNumber = phoneNumber;
            Name = name;
            Email = email;
            Password = password;
            Rolle = rolle;
            Ekspertise = ekspertise;
        }

        // Id på brugeren
        public int userId
        {
            get { return UserId; }
            set { UserId = value; }
        }

        // Telefonnummer
        public string phoneNumber
        {
            get { return PhoneNumber; }
            set { PhoneNumber = value; }
        }

        // Navn
        public string name
        {
            get { return Name; }
            set { Name = value; }
        }

        // Email til login
        public string email
        {
            get { return Email; }
            set { Email = value; }
        }

        // Adgangskode til login
        public string password
        {
            get { return Password; }
            set { Password = value; }
        }

        // Rolle: Kunde, Frisoer eller Admin
        public string rolle
        {
            get { return Rolle; }
            set { Rolle = value; }
        }

        // Hvad frisøren er god til
        public string ekspertise
        {
            get { return Ekspertise; }
            set { Ekspertise = value; }
        }

        // Viser brugeren som tekst uden adgangskode
        public override string ToString()
        {
            return $"UserId: {UserId}, Name: {Name}, Email: {Email}, Rolle: {Rolle}, Ekspertise: {Ekspertise}";
        }
    }
}
