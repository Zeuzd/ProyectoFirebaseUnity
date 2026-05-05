using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public FirebaseScoreManager firebaseScoreManager;
    public int score = 0;
    public TMP_Text scoreText;

    void Start()
    {
        UpdateScoreUI();
    }

    public void SumarPunto()
    {
        score++;
        UpdateScoreUI();

        // Guardar en Firebase
        firebaseScoreManager.GuardarPuntaje(score);
    }

    void UpdateScoreUI()
    {
        scoreText.text = "Puntos: " + score;
    }
}