namespace FaithwordSMS.Api.DTOs
{
    public class RegisterDto

    {
        public string FullName { get; set; } = string.Empty;
        public string Phonenumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

}