using WebAPI.Validation;

namespace WebAPI.Dtos
{
    public class SignupDto
    {
        [NoWhitespace]
        public string Username { get; set; }
        [ValidEmailAddress]
        public string EmailAddress { get; set; }
        public string Password { get; set; }
    }

    public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

}
