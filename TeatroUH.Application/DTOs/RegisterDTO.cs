using System;
using System.Collections.Generic;
using System.Text;
namespace TeatroUH.Application.DTOs
{
    public class RegisterDTO
    {
        public string Nombre { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";

        public int CaptchaA { get; set; }
        public int CaptchaB { get; set; }
        public int CaptchaRespuesta { get; set; }
    }
}
