namespace SSOService.Domain.Entities
{
    public class UserGroupDivision
    {
        public int UserId { get; set; }
        public int GroupId { get; set; }
        public int DivisionId { get; set; }

        public User? User { get; set; }
        public Group? Group { get; set; }
        public Division? Division { get; set; }
    }
}
