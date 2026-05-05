using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public ScoreManager scoreManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Circle"))
        {
            scoreManager.SumarPunto();
            Destroy(other.gameObject);
        }
    }
}