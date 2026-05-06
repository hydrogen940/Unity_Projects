using UnityEngine;

public class FireDamage : MonoBehaviour
{
    float timer = 0f;

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            timer += Time.deltaTime;

            if (timer >= 3f)
            {
                GameManager.instance.Lose("🔥 You burned in fire!");
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            timer = 0f;
        }
    }
}