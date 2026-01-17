using SCHOOL_PROJECT.Models;
using System.Collections.Generic;

namespace SCHOOL_PROJECT.Repository
{
    public interface ICourseRepository
    {
        public List<Course> GetAllCourses();    
        public void Create(Course course);
        public void Delete(int id);
    }
}
