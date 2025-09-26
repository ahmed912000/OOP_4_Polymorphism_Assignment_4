using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_4_Polymorphism
{
    internal class UserDTO
    {

        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public UserDTO(int id, string fullName, string email)
        {
            Id = id;
            FullName = fullName;
            Email = email;
        }
        public User ToUser()
        {
            return new(Id,FullName,Email,null,Guid.Empty);
        }
        public override string ToString()
        {
            return $"Id: {Id}, Full Name: {FullName}, Email: {Email}";
        }

    }
}
