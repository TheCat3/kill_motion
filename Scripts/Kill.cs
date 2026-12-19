using UnityEngine;

public class Kill : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Enemy Detected!");
            Destroy(other.gameObject);
        
        }
    } 
}
