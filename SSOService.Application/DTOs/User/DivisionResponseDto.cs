using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSOService.Application.DTOs.Division
{
    public class DivisionResponseDto
    {
        public int DivisionId { get; set; }
        public string DivisionName { get; set; } = null!;
        public string? Description { get; set; }
    }
}