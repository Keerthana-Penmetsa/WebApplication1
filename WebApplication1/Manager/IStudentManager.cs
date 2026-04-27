using System;
using System.Collections.Generic;
using System.Text;

namespace WebApplication1

{

    public interface IStudentManager
    {

        /// <summary>/// Create Student/// </summary>/// <param name="student"></param>
        Task CreateStudent(Student student);


        /// <summary>/// Get Student By Id/// </summary>/// <param name="id"></param>/// <returns></returns>
        Task<Student> GetStudentById(int id);


        /// <summary>/// Get All Students/// </summary>/// <returns></returns>
        Task<List<Student>> GetAllStudents();


        /// <summary>/// Update Student/// </summary>/// <param name="student"></param>/// <param name="id"></param>
        Task UpdateStudent(Student student);


        /// <summary>/// Delete Student/// </summary>/// <param name="id"></param>
        Task DeleteStudent(int id);

    }

}