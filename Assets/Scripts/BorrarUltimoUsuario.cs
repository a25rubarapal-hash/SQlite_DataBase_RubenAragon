using UnityEngine;
using Mono.Data.Sqlite;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BorrarUltimoUsuario : MonoBehaviour
{
#if UNITY_EDITOR || DEVELOPMENT_BUILD

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard teclado = Keyboard.current;

        if (teclado != null &&
            teclado.leftCtrlKey.isPressed &&
            teclado.leftAltKey.isPressed &&
            teclado.kKey.wasPressedThisFrame)
        {
            EliminarUltimo();
        }
#else
        if (Input.GetKey(KeyCode.LeftControl) &&
            Input.GetKey(KeyCode.LeftAlt) &&
            Input.GetKeyDown(KeyCode.K))
        {
            EliminarUltimo();
        }
#endif
    }

    private void EliminarUltimo()
    {
        string ruta = "URI=file:" + Application.persistentDataPath + "/Users.db";

        using (SqliteConnection conexion = new SqliteConnection(ruta))
        {
            conexion.Open();

            SqliteCommand comando = conexion.CreateCommand();

            comando.CommandText =
                "DELETE FROM Users WHERE UserID = (SELECT MAX(UserID) FROM Users)";

            int eliminados = comando.ExecuteNonQuery();

            comando.Dispose();

            if (eliminados > 0)
                Debug.Log("Último usuario eliminado");
            else
                Debug.Log("No quedan usuarios");
        }
    }

#endif
}