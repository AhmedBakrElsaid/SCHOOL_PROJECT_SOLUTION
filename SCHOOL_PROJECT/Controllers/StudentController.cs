using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using SCHOOL_PROJECT.Models;
using SCHOOL_PROJECT.Models.ViewModels;
using SCHOOL_PROJECT.Repository;
using System;

using System.Collections.Generic;
using System.IO;

namespace SCHOOL_PROJECT.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IHostingEnvironment _environment;
        public StudentController(IStudentRepository studentRepository, ICourseRepository courseRepository,IHostingEnvironment environment)
        {
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
            _environment = environment;
        }
        //List of students
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Student List";
            ViewData["Title"] = "Student List";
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
        public ActionResult Create(Student student,IFormFile StudentPhoto)
        {
            var wwwrootPath = _environment.WebRootPath + "/StudentPictures/";
            Guid guid = Guid.NewGuid();
            String fullPath =System.IO.Path.Combine( wwwrootPath ,guid +  StudentPhoto.FileName);

            using (var FileStream = new FileStream(fullPath, FileMode.Create))
            {
                StudentPhoto.CopyTo(FileStream);
            } ;
            
            student.PhotoName = guid + StudentPhoto.FileName;
            _studentRepository.Create(student);
            List<Student> stdLst = _studentRepository.GetAllStudents();
            return View("Index", stdLst);
        }

        public ViewResult Delete(int id)
        {
            _studentRepository.Delete(id);
            List<Student> stdLst = _studentRepository.GetAllStudents();
            return View("Index", stdLst);
        }

        [HttpGet]
        public ActionResult Register()
        {
            if (TempData["test"] != null){
                int value = (int)TempData["test"];
            }
            
            StudentCourseVM data = new StudentCourseVM();
            data.Students = _studentRepository.GetAllStudents();
            data.Courses = _courseRepository.GetAllCourses();
            return View(data);
        }

        [HttpPost]
        public ActionResult Register(int Id, int CourseId)
        {
            TempData["test"] = 10;
            _studentRepository.Register(Id, CourseId);
            return RedirectToAction("Register");
        }



    }
}
