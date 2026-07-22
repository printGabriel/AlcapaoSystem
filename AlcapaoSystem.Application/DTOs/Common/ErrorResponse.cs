using System;
using System.Collections.Generic;
using System.Text;

namespace AlcapaoSystem.Application.DTOs.Common
{
    public sealed class ErrorResponse
    {
        public int StatusCode { get; init; }
        public string Message { get; init; } = string.Empty;
        public DateTime Timestamp { get; init; }
    }
}