using UnityEngine;

public class Dective : MonoBehaviour
{
    public Enemy_wepon Enemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Enemy.animator.SetBool("Aim", true);
            Enemy.player = other.transform;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Enemy.player = null;
            Enemy.animator.SetBool("Aim", false);
        }
    }
}
