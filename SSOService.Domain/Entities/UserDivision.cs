using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSOService.Domain.Entities
{
    public class UserDivision
    {
        public int UserId { get; set; }
        public int DivisionId { get; set; }

        // Navigation properties
        public User? User { get; set; }
        public Division? Division { get; set; }
    }
}


