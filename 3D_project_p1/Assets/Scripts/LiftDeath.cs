using UnityEngine;

public class LiftDeath : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.Lose("🚫 You used the lift during fire!");
        }
    }
}