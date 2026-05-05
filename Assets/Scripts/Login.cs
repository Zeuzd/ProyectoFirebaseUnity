using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;

    private FirebaseAuth auth;

    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
    }

    public void Login()
    {
        string email = emailInput.text.Trim();
        string password = passwordInput.text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            Debug.LogError("Completa todos los campos ");
            return;
        }

        auth.SignInWithEmailAndPasswordAsync(email, password)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    Debug.LogError("Error en login : " + task.Exception);
                    return;
                }

                Debug.Log("Login exitoso ");

                // Ir al juego
                SceneManager.LoadScene("GameScene");
            });
    }
    public void RecuperarPassword()
    {
        string email = emailInput.text.Trim();

        if (string.IsNullOrEmpty(email))
        {
            Debug.LogError("Ingresa tu correo");
            
            return;
        }

        auth.SendPasswordResetEmailAsync(email)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    Debug.LogError("Error real: " + task.Exception);

                    

                    return;
                }

                Debug.Log("Correo enviado ");

                
            });
    }
}