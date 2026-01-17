using SCHOOL_PROJECT.Models;
using System.Collections.Generic;

namespace SCHOOL_PROJECT.Repository
{
    public interface ITeacherRepository
    {
        public List<Teacher> GetAllTeachers();
        public void Create(Teacher teacher);
        public void Delete(int id);

    }
}
