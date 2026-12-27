using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using UniversityManagementSystem.Model.Enums;

namespace UniversityManagementSystem.Model.DTOs
{
    public class GetStudentDto
    {
        public string FullName { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string NationalID { get; set; } = null!;
        public string Nationality { get; set; } = null!;
        public string StudentCode { get; set; } = null!;
        public string Religion { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int Age { get; set; }
    }
}
