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

        public LoginUser(int userId, string phoneNumber, string name, string email, string password, string rolle)
        {
            UserId = userId;
            PhoneNumber = phoneNumber;
            Name = name;
            Email = email;
            Password = password;
            Rolle = rolle;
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


        public override string ToString()
        {
            return $"UserId: {UserId}, PhoneNumber: {PhoneNumber}, Name: {Name}, Email: {Email}, Password: {Password}, Rolle: {Rolle}";
        }
    }
    
}
