using UnityEngine;

public class LiftTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.Lose("You took the lift! Never use lifts in a fire!");
        }
    }
}