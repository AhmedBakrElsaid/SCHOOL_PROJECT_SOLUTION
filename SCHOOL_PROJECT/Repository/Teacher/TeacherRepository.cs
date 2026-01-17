using SCHOOL_PROJECT.Context;
using SCHOOL_PROJECT.Models;
using System.Collections.Generic;
using System.Linq; // Add this at the top of the file

namespace SCHOOL_PROJECT.Repository
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly MyDbContext _myDbContext;

        public TeacherRepository (MyDbContext myDbContext)
        {
            _myDbContext = myDbContext;
        }   
        public void Create(Teacher teacher)
        {
            _myDbContext.Teachers.Add(teacher);
            _myDbContext.SaveChanges();

        }

        public void Delete(int id)
        {
            Teacher teacher = (from tchrObj in _myDbContext.Teachers
                               where tchrObj.TeacherId == id
                               select tchrObj).FirstOrDefault();
            _myDbContext.Teachers.Remove(teacher);
            _myDbContext.SaveChanges();
        }

        public List<Teacher> GetAllTeachers()
        {
            List<Teacher> teachers = (from tchrObj in _myDbContext.Teachers select tchrObj).ToList();

            return teachers;
        }
    }
}
