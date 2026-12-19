using UnityEngine;

public class Dective_follow : MonoBehaviour
{
    public AI Enemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Enemy.player = other.transform;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Enemy.player = null;
        }
    }
}
