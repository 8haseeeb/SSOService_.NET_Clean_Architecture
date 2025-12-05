using System;

namespace SSOService.Application.DTOs.UserGroupDivision
{
    public class UserGroupDivisionDto
    {
        public int UserId { get; set; }
        public int GroupId { get; set; }
        public int DivisionId { get; set; }

        // Optional: For easy read, include names
        public string? Username { get; set; }
        public string? GroupName { get; set; }
        public string? DivisionName { get; set; }
    }
}
