using System;
using System.Collections.Generic;
using System.Text;

namespace AlcapaoSystem.Application.DTOs.Auth
{
    public sealed class TokenResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}
