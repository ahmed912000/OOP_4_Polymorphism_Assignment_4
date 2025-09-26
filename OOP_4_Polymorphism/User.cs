

namespace OOP_4_Polymorphism
{
    internal class User
    {

        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Guid SecurityStamp { get; set; }

        public User(int id, string fullName, string email, string password, Guid securityStamp)
        {
            Id = id;
            FullName = fullName;
            Email = email;
            Password = password;
            SecurityStamp = securityStamp;
        }
        public UserDTO ToDTO()
        {
            return new(Id,FullName,Email);
        }
        public override string ToString()
        {
            return $"Id: {Id}, Full Name: {FullName}, Email: {Email}, Password: {Password}, Security Stamp: {SecurityStamp}";
        }

    }
}
