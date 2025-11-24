using PaymentAPI.Dto;
using PaymentAPI.Models;

namespace PaymentAPI.Repositories
{
    public class StudentRepositories : iStudentRepositories
    {
        private readonly ApplicationContext _context;   

        public StudentRepositories(ApplicationContext context)
        {
            _context = context;
        }

        public List<T1> GetAllStudents()
        {
            return _context.Students.ToList();
        }

        public string AddStudent(StudentDto student)
        {
            _context.Students.Add(new T1
            {
                StudentName = student.StudentName,
                Class  = student.Class,
                Age = student.Age,
                City = student.City,    
                Email = student.Email,
                FatherName = student.FatherName,
                MotherName = student.MotherName,
                DOB = student.DOB

            }
                );

            _context.SaveChanges();
            return "Student Added Successfully";
        }

        public string UpdateStudent(StudentDtoUpdate student)
        {
            var data = _context.Students.FirstOrDefault(x=>x.Id == student.Id);

            data.Age = student.Age;
            data.StudentName = student.StudentName;
            data.City = student.City;
            data.Email = student.Email;
            data.Class = student.Class; 
            data.MotherName = student.MotherName;
            data.FatherName = student.FatherName;
            data.DOB = student.DOB;

            _context.Students.Update(data);
            _context.SaveChanges(true);
            return "Student Updated Successfully";

        }
    }
}
