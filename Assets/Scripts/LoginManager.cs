using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    [SerializeField] private DatabaseManager database;
    [SerializeField] private TMP_InputField usuario;
    [SerializeField] private TMP_InputField password;
    [SerializeField] private TMP_Text textoError;
    [SerializeField] private TMP_Text textoMensaje;
    [SerializeField] private CanvasGroup popIn;
    [SerializeField] private string escenaDestino;

    private bool sesionIniciada = false;

    void Start()
    {
        textoError.text = "";
        textoError.color = Color.red;

        password.contentType = TMP_InputField.ContentType.Password;
        password.asteriskChar = '*';

        popIn.alpha = 0;
        popIn.interactable = false;
        popIn.blocksRaycasts = false;
    }

    public void Registrar()
    {
        if (popIn.alpha > 0)
            return;

        textoError.text = "";

        if (string.IsNullOrWhiteSpace(usuario.text))
        {
            textoError.text = "Introduce un usuario";
            return;
        }

        if (password.text.Length < 8)
        {
            textoError.text = "Mínimo 8 caracteres";
            return;
        }

        if (database.BuscarPassword(usuario.text) != null)
        {
            textoError.text = "Este usuario ya existe";
            return;
        }

        database.Registrar(usuario.text, PasswordHash.Crear(password.text));

        MostrarMensaje("Te has registrado");
    }

    public void IniciarSesion()
    {
        if (popIn.alpha > 0)
            return;

        textoError.text = "";

        string passwordGuardado = database.BuscarPassword(usuario.text);

        if (passwordGuardado == null)
        {
            textoError.text = "Usuario no encontrado";
            return;
        }

        if (!PasswordHash.Comprobar(password.text, passwordGuardado))
        {
            textoError.text = "Contraseña incorrecta";
            return;
        }

        sesionIniciada = true;

        MostrarMensaje("Has iniciado sesión");
    }

    private void MostrarMensaje(string mensaje)
    {
        textoMensaje.text = mensaje;

        popIn.alpha = 1;
        popIn.interactable = true;
        popIn.blocksRaycasts = true;
    }

    public void Aceptar()
    {
        popIn.alpha = 0;
        popIn.interactable = false;
        popIn.blocksRaycasts = false;

        if (sesionIniciada)
        {
            SceneManager.LoadScene(escenaDestino);
        }
    }
}