using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace d21_student_api.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Major { get; set; }
        public int GraduationYear { get; set; }
    }
}