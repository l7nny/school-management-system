using FaithwordSMS.Api.Auth.Models;

namespace FaithwordSMS.Api.Auth.DTOs
{
    public class RegisterDto

    {
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public Role Role { get; set; }
    }

}