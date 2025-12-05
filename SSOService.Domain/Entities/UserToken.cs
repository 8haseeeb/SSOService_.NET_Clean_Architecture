using System;

namespace SSOService.Domain.Entities
{
    public class UserToken
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string RefreshToken { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }

        public User? User { get; set; }
    }
}
