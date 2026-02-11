using System;
using System.Collections.Generic;
using System.Text;
namespace TeatroUH.Application.DTOs
{
    public class LoginDTO
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";

        // captcha
        public int CaptchaA { get; set; }
        public int CaptchaB { get; set; }
        public int CaptchaRespuesta { get; set; }
    }
}
