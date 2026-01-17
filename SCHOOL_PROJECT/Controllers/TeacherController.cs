using Microsoft.AspNetCore.Mvc;
using SCHOOL_PROJECT.Models;
using SCHOOL_PROJECT.Repository;
using System.Collections.Generic;

namespace SCHOOL_PROJECT.Controllers
{
    public class TeacherController : Controller
    {
        private readonly ITeacherRepository _teacherRepository;

        public TeacherController(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        [HttpGet]
        public ActionResult Index()
        {
            List<Teacher> teachers = _teacherRepository.GetAllTeachers();
            return View();
        }

        [HttpGet]
        public ViewResult Create()
        {
            return View();
        }


        [HttpPost]
        public ActionResult Create (Teacher teacher)
        {
            if (teacher != null)
            {
                _teacherRepository.Create(teacher);
            }
            
            return View();
        }

        public ActionResult Delete (int id)
        {
            if (id > 0)
            {
                _teacherRepository.Delete(id);
            }
                
            return View();
        }
    }
}
