using UnityEngine;

public class enemy_bullet : MonoBehaviour
{
 public float speed = 15f;
    private Vector3 dir;

    void Start()
    {
        // أول ما الرصاصة تتولد، تبص على مكان اللاعب الحالي وتثبت الاتجاه
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            dir = (player.transform.position - transform.position).normalized;
        }
        else
        {
            dir = transform.forward;
        }

        Destroy(gameObject, 3f);
    }

    void Update()
    {
        // يمشي في نفس الاتجاه اللي اتحدد في Start فقط
        transform.position += dir * speed * Time.deltaTime;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<Player>().take_damage();
            Destroy(gameObject);
        }
    }

}
