using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using d21_student_api.Models;

namespace d21_student_api.Repositories
{
    public interface IStudentRepository
    {
        //Task<T> means "a T that will be ready later", once the DB answers
        Task<List<Student>> GetAllAsync();
        Task<Student> AddAsync(Student student);

    }
}