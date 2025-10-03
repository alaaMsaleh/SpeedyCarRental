using System.ComponentModel.DataAnnotations;

namespace SpeedyCarRental.DTO
{
    public class UserDTO

    {
      
        public string DisplayName { get; set; }= null!;
        public string Token { get; set; } = null!;
       
        public string Email { get; set; } = null!;
    }
}
