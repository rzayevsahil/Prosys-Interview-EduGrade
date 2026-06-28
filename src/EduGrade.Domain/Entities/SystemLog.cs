using System;
using EduGrade.Domain.Common;

namespace EduGrade.Domain.Entities
{
    public class SystemLog : BaseEntity
    {
        public int? UserId { get; set; }
        public string? Username { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? IpAddress { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}