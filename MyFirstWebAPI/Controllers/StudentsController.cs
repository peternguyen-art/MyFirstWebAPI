using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstWebAPI.Data;
using MyFirstWebAPI.Models;

namespace MyFirstWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly MyFirstWebAPIContext _context;

        public StudentsController(MyFirstWebAPIContext context)
        {
            _context = context;
        }

        [HttpGet]
        //to get/ retrieve data from the API
        public IActionResult GetStudent()
        {
            //return a list of students
            var students = _context.Student.ToList();
            //http response code 200
            return Ok(students);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            //return one student by id
            Student student = _context.Student.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPost]
        //to send data to the API
        public IActionResult PostStudent(Student student)
        {
            try
            {
                _context.Student.Add(student);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                //return a bad request response with the error message
                //exception handling
                //http response code 400
                return BadRequest(ex.Message);
            }
            //http response code 201
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            Student student = _context.Student.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            try
            {
                _context.Student.Remove(student);
                _context.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public IActionResult PutStudent(Student student)
        {
            //var s = _context.Student.Find(student.Id);
            //if (s == null)
            //{
            //    return NotFound();
            //}
            //try
            //{
            //    s.Name = student.Name;
            //    s.Age = student.Age;
            //    _context.Student.Update(s);
            //    _context.SaveChanges();
            //}catch (Exception ex)
            //{
            //    return BadRequest(ex.Message);
            //}
            //return Ok();

            try
            {
                _context.Entry(student).State = EntityState.Modified;
                //instead of changing each property one by one
                //we use Entry(student).State to modify the State of the Entry student to the new record
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok();
        }

    }
}
