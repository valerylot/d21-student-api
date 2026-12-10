using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using d21_student_api.Models;
using d21_student_api.Repositories;

namespace d21_student_api.Services
{
    public class StudentServices : IStudentServices
    {

        private readonly IStudentRepository _repository;
        public StudentServices(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<Student> CreateAsync(Student student)
        {
            return await _repository.AddAsync(student);

        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}