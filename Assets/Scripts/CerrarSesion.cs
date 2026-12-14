using UnityEngine;
using UnityEngine.SceneManagement;

public class CerrarSesion : MonoBehaviour
{
    [SerializeField] private string escenaLogin;

    public void Return()
    {
        SceneManager.LoadScene(escenaLogin);
    }
}