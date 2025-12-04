using MySql.Data.MySqlClient;
using System;
public class Database
{
    private MySqlConnection connection;

    public Database()
    {
        connection = new MySqlConnection("server=localhost;database=merca_link;uid=root;pwd=;");
        //Conexion a la base de datos
    }

    public void OpenConnection()
    {
        if (connection.State == System.Data.ConnectionState.Closed)
            connection.Open();
    }

    public void CloseConnection()
    {
        if (connection.State == System.Data.ConnectionState.Open)
            connection.Close();
    }

    public MySqlConnection GetConnection()
    {
        return connection;
    }
}
