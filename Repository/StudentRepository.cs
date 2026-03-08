 
using MySql.Data.MySqlClient;
using Student_App_UsingADO.Database;

namespace Student_App_UsingADO.Repository;

public class StudentRepository
{
    private DbConnection _dbConnection;

    public StudentRepository(DbConnection DbConnection)
    {
        _dbConnection = DbConnection;
    }

    public void AddStudent()
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();
    
        string name = "Gowher";
        int age = 44;
    
        string sqlInsert = $"insert into students(name,age) values('{name}',{age})";
    
        using var cmd = new MySqlCommand(sqlInsert, conn);
        cmd.ExecuteNonQuery();
    
        Console.WriteLine($"Student inserted: {name} ({age})");
    }
    public void GetStudents()
    {
        var conn = _dbConnection.GetConnection();
        conn.Open();
        string sqlSelect = "SELECT * FROM students";

        using var cmd = new MySqlCommand(sqlSelect, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            Console.WriteLine(
                reader["id"] + " " +
                reader["name"] + " " +
                reader["age"]);
        }
    }
    public void updateStudents()
    {
        var conn = _dbConnection.GetConnection();
        conn.Open();
        string sqlupdate = "update students set name='Ahmad', age=25 WHERE id=1";
        using var cmd = new MySqlCommand(sqlupdate, conn);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Student updated");

    }
    
    public void DeleteStudent()
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();

        string sqlDelete = "delete from students where id=1";

        using var cmd = new MySqlCommand(sqlDelete, conn);
        cmd.ExecuteNonQuery();

        Console.WriteLine("Student deleted");
    }
}