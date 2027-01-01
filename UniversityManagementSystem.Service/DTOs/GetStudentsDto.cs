using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityManagementSystem.Service.DTOs
{
    public class GetStudentsDto 
    {
        public string Id { get; set; } = null!;
        public string FullName { get; set; } = null!;
    }
}
