using UnityEngine;
using Mono.Data.Sqlite;

public class DatabaseManager : MonoBehaviour
{
    private string ruta;

    void Awake()
    {
        ruta = "URI=file:" + Application.persistentDataPath + "/Users.db";

        using (SqliteConnection conexion = new SqliteConnection(ruta))
        {
            conexion.Open();

            SqliteCommand comando = conexion.CreateCommand();

            comando.CommandText = @"CREATE TABLE IF NOT EXISTS Users (
                UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL CHECK(length(Password) >= 8)
            )";

            comando.ExecuteNonQuery();
            comando.Dispose();
        }
    }

    public string BuscarPassword(string usuario)
    {
        using (SqliteConnection conexion = new SqliteConnection(ruta))
        {
            conexion.Open();

            SqliteCommand comando = conexion.CreateCommand();

            comando.CommandText =
                "SELECT Password FROM Users WHERE Username = @usuario";

            comando.Parameters.AddWithValue("@usuario", usuario);

            object resultado = comando.ExecuteScalar();

            comando.Dispose();

            if (resultado == null)
                return null;

            return resultado.ToString();
        }
    }

    public void Registrar(string usuario, string password)
    {
        using (SqliteConnection conexion = new SqliteConnection(ruta))
        {
            conexion.Open();

            SqliteCommand comando = conexion.CreateCommand();

            comando.CommandText =
                "INSERT INTO Users (Username, Password) VALUES (@usuario, @password)";

            comando.Parameters.AddWithValue("@usuario", usuario);
            comando.Parameters.AddWithValue("@password", password);

            comando.ExecuteNonQuery();
            comando.Dispose();
        }
    }
}