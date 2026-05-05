using UnityEngine;
using Firebase.Database;
using Firebase.Auth;
using Firebase.Extensions;

public class FirebaseScoreManager : MonoBehaviour
{
    private DatabaseReference dbRef;
    private FirebaseAuth auth;

    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;

        dbRef = FirebaseDatabase.GetInstance("https://unityleaderboard-ce110-default-rtdb.firebaseio.com/").RootReference;
    }

    public void GuardarPuntaje(int score)
    {
        string userId = auth.CurrentUser.UserId;

        dbRef.Child("puntajes").Child(userId).GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                int puntajeActual = 0;

                if (task.Result.Exists)
                {
                    puntajeActual = int.Parse(task.Result.Value.ToString());
                }

                //  Solo guarda si es mayor
                if (score > puntajeActual)
                {
                    dbRef.Child("puntajes").Child(userId).SetValueAsync(score);
                    Debug.Log("Nuevo récord guardado ");
                }
                else
                {
                    Debug.Log("No supera el récord actual");
                }
            }
        });
    }
}