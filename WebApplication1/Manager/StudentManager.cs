using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Exceptions;

namespace WebApplication1
{
    public class StudentManager : IStudentManager
    {
        private readonly StudentDbContext _context;

        public StudentManager(StudentDbContext context)
        {
            _context = context;
        }

        // CREATE
        public async Task CreateStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            if (string.IsNullOrWhiteSpace(student.Name))
                throw new ArgumentException("Name is required");

            if (string.IsNullOrWhiteSpace(student.RollNumber))
                throw new ArgumentException("Roll number is required");

            if (string.IsNullOrWhiteSpace(student.Course))
                throw new ArgumentException("Course is required");

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }

        // GET ALL
        public async Task<List<Student>> GetAllStudents()
        {
            return await _context.Students.ToListAsync();
        }

        // GET BY ID
        public async Task<Student> GetStudentById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid Id");

            var student = await _context.Students.FindAsync(id);

            if (student == null)
                throw new StudentNotFoundException($"Student {id} not found");

            return student;
        }

        // UPDATE
        public async Task UpdateStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            var existing = await _context.Students.FindAsync(student.Id);

            if (existing == null)
                throw new StudentNotFoundException("Student not found");

            existing.Name = student.Name;
            existing.RollNumber = student.RollNumber;
            existing.Course = student.Course;

            await _context.SaveChangesAsync();
        }

        // DELETE
        public async Task DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                throw new StudentNotFoundException("Student not found");

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
}