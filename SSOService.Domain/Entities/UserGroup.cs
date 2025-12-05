using System.ComponentModel.DataAnnotations.Schema;

namespace SSOService.Domain.Entities
{
    public class UserGroup
    {
        public int UserId { get; set; }
        public int GroupId { get; set; }

        // Navigation properties (NOT required)
        public User? User { get; set; }
        public Group? Group { get; set; }
    }
}
