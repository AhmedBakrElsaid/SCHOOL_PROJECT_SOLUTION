using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using SCHOOL_PROJECT.Models;
using SCHOOL_PROJECT.Repository;
using SCHOOL_PROJECT.Repository;
using System.Collections.Generic;

namespace SCHOOL_PROJECT.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository _studentRepository;
        public StudentController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }
        //List of students
        [HttpGet]
        public ActionResult Index()
        {
            List<Student> stdLst = _studentRepository.GetAllStudents();
            return View(stdLst);
        }

        //Render\ the creation view
        [HttpGet]
        public ViewResult Create()
        {
            return View();
        }
        //Create a new student

        [HttpPost]
        public ActionResult Create(Student student)
        {
            _studentRepository.Create(student);
            return View();
        }

        public ViewResult Delete(int id)
        {
            _studentRepository.Delete(id);
            return View();
        }

        [HttpGet]
        public ActionResult Register()
        {

            return View();
        }

        [HttpPost]
        public ActionResult Register(int StudentId, int CourseId)
        {
            _studentRepository.Register(StudentId, CourseId);
            return View();
        }



    }
}
