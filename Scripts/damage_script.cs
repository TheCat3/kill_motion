using UnityEngine;

public class damage_script : MonoBehaviour
{
    BoxCollider boxCollider;
    public AI ai_script;
    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
void collider_enable()
    {
        boxCollider.enabled = true;
    }
    void collider_disable()
    {
        boxCollider.enabled = false;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Player>().take_damage();
            
        }

    }
    public void attack_finish()
    {
        ai_script.EndAttack();
    }
}
