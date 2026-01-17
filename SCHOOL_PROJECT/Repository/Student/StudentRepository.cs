using Microsoft.EntityFrameworkCore.Migrations.Operations;
using SCHOOL_PROJECT.Context;
using SCHOOL_PROJECT.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SCHOOL_PROJECT.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly MyDbContext _myDbConnecyion;

        public StudentRepository(MyDbContext myDbContext)
        {
            _myDbConnecyion = myDbContext;
        }

        public List<Student> GetAllStudents()
        {
            try
            {
                List<Student> students = (from stdsObj in _myDbConnecyion.Students select stdsObj).ToList();
                return students;
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                //Insert the error in the database
                return null;
            }

        }


        public void Create(Student student)
        {
            _myDbConnecyion.Students.Add(student);
            _myDbConnecyion.SaveChanges();
        }

        public void Delete(int id)
        {
            Student student = (from stdsObj in _myDbConnecyion.Students
                               where stdsObj.Id == id
                               select stdsObj).FirstOrDefault();
            _myDbConnecyion.Students.Remove(student);
            _myDbConnecyion.SaveChanges();
        }

       

        public void Register(int StudentId, int CourseId)
        {
            _myDbConnecyion.StudentCourses.Add(new StudentCourse
            {
                StudentId = StudentId,
                CourseId = CourseId
            });
            _myDbConnecyion.SaveChanges();
        }
    }
}
