using System.Collections.Generic;

namespace SSOService.Domain.Entities
{
    public class Group
    {
        public int GroupId { get; set; }
        public required string GroupName { get; set; }
        public required string Description { get; set; }

        // Navigation properties
        public List<UserGroup> UserGroups { get; set; } = new();
        public List<UserGroupDivision> UserGroupDivisions { get; set; } = new(); 
    }
}
