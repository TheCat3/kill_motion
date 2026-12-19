
using UnityEngine;

public class bullet : MonoBehaviour
{
    
    public float speed = 20f;
    private Rigidbody rb;

    void Start()
    {
        
        rb = GetComponent<Rigidbody>();


        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<Enemy_wepon>().death_enemy();
            
        }
        if (other.CompareTag("Enemy_follow"))
        {
            other.GetComponent<AI>().death_enemy();
            
        }
    }
}
