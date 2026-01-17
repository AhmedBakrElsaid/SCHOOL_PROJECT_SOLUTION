using System.Linq;
using System.Collections.Generic;
using System;

using System.Threading.Tasks;
using SCHOOL_PROJECT.Models;


namespace SCHOOL_PROJECT.Repository
{
    public interface IStudentRepository
    {
        
        public List <Student> GetAllStudents();

        public void Create(Student student);
        public void Delete(int id);

        public void Register(int StudentId, int CourseId);
    }
}
