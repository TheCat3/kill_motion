using UnityEngine;

public class Enemy_wepon : MonoBehaviour
{
    GameManager gameManager;
    public GameObject Gun;
    public GameObject body;
    public Animator animator;
    public GameObject bulletPrefab; // Prefab الرصاصة
    public Transform firePoint;     // مكان خروج الرصاصة
    public float fireDelay = 1.5f;  // وقت بين كل طلقة والتانية

bool can_shoot = true;
    public Transform player;
    private float timer = 0f;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        // لو اللاعب موجود، يبص عليه
       
    }

    void Update()
    {
        if (player == null) return;

        // يبص على اللاعب
        if (can_shoot){
        transform.LookAt(player);
        }
        // يضرب كل شوية
        timer += Time.deltaTime;
        if (timer >= fireDelay && can_shoot)
        {
            animator.SetTrigger("shoot");
            timer = 0f;
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
             Debug.Log("Player Detected!");
            animator.SetBool("Aim", true);
            player = other.transform;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = null;
            animator.SetBool("Aim", false);
        }
    }
    void destroy_drop()
    {
        // لو العدو اتدمر، يبطل يضرب
        GameObject droppedGun = Instantiate(Gun, firePoint.position, firePoint.rotation);

        Rigidbody rb = droppedGun.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(transform.forward * 0.5f, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);
        }
    }
    public void death_enemy()
    {
        destroy_drop();
        GetComponent<Collider>().enabled = false; 
        gameManager.enemys_killed--; 
            can_shoot = false; 
        animator.SetTrigger("death");
        Destroy(gameObject, 3f); 
    }
}
