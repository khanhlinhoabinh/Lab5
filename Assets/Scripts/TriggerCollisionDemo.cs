using UnityEngine;

public class TriggerCollisionDemo : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger with: " + other.gameObject.name);
    }

    void OnCollisionEnter(Collision col)
    {
        Debug.Log("Collision with: " + col.gameObject.name);
    }
}
