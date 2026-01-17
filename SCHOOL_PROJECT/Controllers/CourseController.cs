using Microsoft.AspNetCore.Mvc;
using SCHOOL_PROJECT.Models;
using SCHOOL_PROJECT.Repository;
using System.Collections.Generic;

namespace SCHOOL_PROJECT.Controllers
{
    public class CourseController : Controller
    {
       private readonly ICourseRepository _courseRepository;

        public CourseController(ICourseRepository courseRepository)
         {
              _courseRepository = courseRepository;
        }

        [HttpGet]
        public ActionResult Index()
        {
            List<Course> courses = _courseRepository.GetAllCourses();
            return View(courses);
        }

        [HttpGet]

        public ViewResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Course course)
        {
            if (course != null)
            {
                _courseRepository.Create(course);
            }
            
            return View();
        }

        public ActionResult Delete(int id)
        {
            if (id > 0)
            {
                _courseRepository.Delete(id);
            }
            return View();
        }




    }
}
