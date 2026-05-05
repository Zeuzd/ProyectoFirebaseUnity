using UnityEngine;
using Firebase.Database;
using Firebase.Extensions;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class LeaderboardManager : MonoBehaviour
{
    public TMP_Text leaderboardText;

    private DatabaseReference dbRef;

    void Start()
    {
        //  Conectar con Firebase (USA TU URL)
        dbRef = FirebaseDatabase.GetInstance("https://unityleaderboard-ce110-default-rtdb.firebaseio.com/").RootReference;

        CargarLeaderboard();
    }

    public void CargarLeaderboard()
    {
        dbRef.Child("puntajes").GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                List<(string userId, int score)> lista = new List<(string, int)>();

                foreach (var user in task.Result.Children)
                {
                    int score = int.Parse(user.Value.ToString());
                    lista.Add((user.Key, score));
                }

                var top = lista.OrderByDescending(x => x.score).Take(10);

                leaderboardText.text = "TOP SCORES\n";

                foreach (var item in top)
                {
                    //  Buscar nombre del usuario
                    dbRef.Child("usuarios").Child(item.userId).Child("nombre")
                    .GetValueAsync().ContinueWithOnMainThread(nameTask =>
                    {
                        if (nameTask.IsCompleted)
                        {
                            string nombre = nameTask.Result.Value.ToString();
                            leaderboardText.text += nombre + " - " + item.score + "\n";
                        }
                    });
                }
            }
        });
    }
}