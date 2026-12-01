namespace KlasseLib
{
    public class LoginUser
    {
        // instance variables

        private int UserId;
        private string PhoneNumber;
        private string Name;
        private string Email;
        private string Password;
        private string Rolle;
        private string Ekspertise;

        // Fortæller om brugeren har adgang til frisørdelen af systemet
        public bool erFrisoer { get; set; } = false;

        // Fortæller om brugeren har adgang til admin-delen af systemet
        public bool erAdmin { get; set; } = false;

        public LoginUser(int userId, string phoneNumber, string name, string email, string password, string rolle, string ekspertise, bool erFrisoer = false, bool erAdmin = false)
        {
            UserId = userId;
            PhoneNumber = phoneNumber;
            Name = name;
            Email = email;
            Password = password;
            Rolle = rolle;
            Ekspertise = ekspertise;
            this.erFrisoer = erFrisoer;
            this.erAdmin = erAdmin;
        }

        public int userId
        {
            get { return UserId; }
            set { UserId = value; }
        }

        public string phoneNumber
        {
            get { return PhoneNumber; }
            set { PhoneNumber = value; }
        }

        public string name
        {
            get { return Name; }
            set { Name = value; }
        }

        public string email
        {
            get { return Email; }
            set { Email = value; }
        }

        public string password
        {
            get { return Password; }
            set { Password = value; }
        }

        public string rolle
        {
            get { return Rolle; }
            set { Rolle = value; }
        }

        // US-6: kun udfyldt for frisører, tom for kunder
        public string ekspertise
        {
            get { return Ekspertise; }
            set { Ekspertise = value; }
        }


        public override string ToString()
        {
            return $"UserId: {UserId}, PhoneNumber: {PhoneNumber}, Name: {Name}, Email: {Email}, Rolle: {Rolle}, Ekspertise: {Ekspertise}, ErFrisoer: {erFrisoer}, ErAdmin: {erAdmin}";
        }
    }

}
