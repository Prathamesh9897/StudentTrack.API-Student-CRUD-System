using PaymentAPI.Dto;
using PaymentAPI.Models;

namespace PaymentAPI.Repositories
{
    public interface iStudentRepositories
    {
        List<T1> GetAllStudents();
        string AddStudent(StudentDto student);
        string UpdateStudent(StudentDtoUpdate student);
    }
}
