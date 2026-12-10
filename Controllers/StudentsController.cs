using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using d21_student_api.Models;
using d21_student_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace d21_student_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentServices _service;
        public StudentsController(IStudentServices service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpPost("add")]
        public async Task<ActionResult<Student>> Create([FromBody] Student student)
        {
            return Ok(await _service.CreateAsync(student));
        }
    }
}