using System.Collections.Generic;

namespace SSOService.Domain.Entities
{
    public class Division
    {
        public int DivisionId { get; set; }
        public required string DivisionName { get; set; }
        public string? Description { get; set; }

        // Navigation properties
        public List<UserGroupDivision> UserGroupDivisions { get; set; } = new();

        // <-- Add this for direct UserDivision relationship
        public ICollection<UserDivision> UserDivisions { get; set; } = new List<UserDivision>();
    }
}
