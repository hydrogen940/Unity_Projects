using UnityEngine;

public class FireBehavior : MonoBehaviour
{
    public float fireHealth = 5f; // total strength of fire

    public void Extinguish(float amount)
    {
        fireHealth -= amount;

        if (fireHealth <= 0f)
        {
            gameObject.SetActive(false);
        }
    }
}