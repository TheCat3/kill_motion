using UnityEngine;
using UnityEngine.AI;

public class AI : MonoBehaviour
{
    GameManager gameManager;
    private NavMeshAgent agent;
    public Transform player;
    bool isAttacking = false;
    public Animator animator;
    
    public float moveSpeed = 5f;
    public float stopDistance = 5f; // مسافة التوقف للهجوم (تقدر تعدلها من الـ Inspector)
    public float attackCooldown = 3f;
    public bool followPlayer = false;
    private float cooldownTimer = 0f;

    void Start()
    {
         gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.stoppingDistance = stopDistance; // ربط المسافة بالـ Agent
        }
    }

    void Update()
    {
        if (player == null || agent == null) return;

        // تقليل وقت الانتظار باستمرار
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        // حساب المسافة الفعلية بين العدو واللاعب (أدق من remainingDistance)
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

if (distanceToPlayer > stopDistance && followPlayer && cooldownTimer <= 0f&& !isAttacking)
{
    agent.isStopped = false;
    agent.speed = moveSpeed;
    agent.SetDestination(player.position);
    animator.SetBool("walk", true);
}
else
{
    agent.isStopped = true;
    animator.SetBool("walk", false);

    Vector3 direction = (player.position - transform.position).normalized;
    direction.y = 0;

    if (direction != Vector3.zero && followPlayer)
    {
        transform.rotation = Quaternion.LookRotation(direction);
    }

    if (cooldownTimer <= 0f && !isAttacking)
    {
        isAttacking = true;
        animator.SetTrigger("attack");
        cooldownTimer = attackCooldown;
    }
}
    }
        public void death_enemy()
    {
        GetComponent<Collider>().enabled = false;

        gameManager.enemys_killed--; // يقلل عدد الأعداء المقتولين
        followPlayer = false; // يمنع العدو من إطلاق النار بعد الموت
        animator.SetTrigger("death");
        Destroy(gameObject, 3f); // بعد ثانية واحدة من الموت، يدمر جسم العدو
    }
    public void EndAttack()
{
    isAttacking = false;
    

}
}