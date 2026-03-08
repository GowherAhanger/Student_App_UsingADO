using Student_App_UsingADO.Database;
using Student_App_UsingADO.Repository;

namespace Student_App_UsingADO;

class Program
{
    static void Main(string[] args)
    {
        DbConnection dbConnection = new DbConnection();

        StudentRepository repository = new StudentRepository(dbConnection);

        repository.AddStudent();
        repository.GetStudents();
        repository.DeleteStudent();
        repository.updateStudents();
    }
}