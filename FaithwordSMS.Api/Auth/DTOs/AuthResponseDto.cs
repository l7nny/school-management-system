using FaithwordSMS.Api.Auth.Models;

namespace FaithwordSMS.Api.Auth.DTOs
{
    public class AuthResponseDto
    {
        public string FullName { get; set; } = string.Empty;
         public Role Role { get; set; } 
         public string Token  { get; set; } = string.Empty;
         

    }

}