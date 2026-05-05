using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine.SceneManagement;

public class RegisterManager : MonoBehaviour
{
    public TMP_InputField nombreInput;
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;

    private FirebaseAuth auth;
    private DatabaseReference dbRef;

    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        dbRef = FirebaseDatabase.GetInstance("https://unityleaderboard-ce110-default-rtdb.firebaseio.com/").RootReference;
    }

    public void Registrar()
    {
        string nombre = nombreInput.text.Trim();
        string email = emailInput.text.Trim();
        string password = passwordInput.text;

        //  Validaciones básicas
        if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            Debug.LogError("Completa todos los campos ");
            return;
        }

        if (password.Length < 6)
        {
            Debug.LogError("La contraseña debe tener mínimo 6 caracteres ");
            return;
        }

        //  1. Crear usuario en Firebase Auth
        auth.CreateUserWithEmailAndPasswordAsync(email, password)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    Debug.LogError("Error en registro: " + task.Exception);
                    return;
                }

                //  Usuario creado
                string userId = task.Result.User.UserId;

                //  2. Guardar datos en Database
                GuardarDatosUsuario(userId, nombre, email);
            });
    }

    void GuardarDatosUsuario(string userId, string nombre, string email)
    {
        dbRef.Child("usuarios").Child(userId).Child("nombre").SetValueAsync(nombre);
        dbRef.Child("usuarios").Child(userId).Child("email").SetValueAsync(email)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted)
                {
                    Debug.Log("Usuario registrado y guardado ");

                    //  Ir al juego
                    SceneManager.LoadScene("GameScene");
                }
                else
                {
                    Debug.LogError("Error guardando datos ");
                }
            });
    }
}