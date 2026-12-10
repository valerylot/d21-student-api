using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using d21_student_api.Models;

namespace d21_student_api.Services
{
    public interface IStudentServices
    {
        Task<List<Student>> GetAllAsync();
        Task<Student> CreateAsync(Student student);
    }
}