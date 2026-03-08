namespace Student_App_UsingADO.Database;

using MySql.Data.MySqlClient;

public class DbConnection
{
    private string connectionString = "server=localhost;database=gowher;uid=gowher;pwd=gowher@95;";

    public MySqlConnection GetConnection()
    {
        MySqlConnection conn = null;

        try
        {
            conn = new MySqlConnection(connectionString);
            conn.Open();
            Console.WriteLine("Connected to database");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            if (conn != null)
            {
                conn.Close();
                Console.WriteLine("Connection closed");
            }
        }

        return conn;
    }
}