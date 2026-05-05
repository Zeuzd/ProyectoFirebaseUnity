using UnityEngine;
using Firebase.Database;
using Firebase.Extensions;
using Firebase.Auth;

public class DatabaseManager : MonoBehaviour
{
    private DatabaseReference dbRef;
    private FirebaseAuth auth;

    void Start()
    {
        dbRef = FirebaseDatabase.DefaultInstance.RootReference;
        auth = FirebaseAuth.DefaultInstance;
    }

    public void GuardarNombre(string nombre)
    {
        string userId = auth.CurrentUser.UserId;

        dbRef.Child("usuarios").Child(userId).Child("nombre").SetValueAsync(nombre)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted)
                {
                    Debug.Log("Nombre guardado correctamente ");
                }
                else
                {
                    Debug.LogError("Error al guardar nombre ");
                }
            });
    }
}