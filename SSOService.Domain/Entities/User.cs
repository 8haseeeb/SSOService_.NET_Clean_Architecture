using System.Collections.Generic;

namespace SSOService.Domain.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        // Navigation properties
        public ICollection<UserGroup> UserGroups { get; set; } = new List<UserGroup>();
        public ICollection<UserGroupDivision> UserGroupDivisions { get; set; } = new List<UserGroupDivision>();
        public ICollection<UserToken> UserTokens { get; set; } = new List<UserToken>();

        // <-- Add this for direct UserDivision relationship
        public ICollection<UserDivision> UserDivisions { get; set; } = new List<UserDivision>();
    }
}
