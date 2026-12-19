
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float jumpForce = 6f;
    public float gravity = -15f;

    [Header("Camera")]
    public float mouseSensitivity = 2f;
    public Transform playerCamera;

    [Header("Weapon")]
    public GameObject interact_text;
    public GameObject Gun;
    public GameObject weapon;
    public Transform firePoint;
    public GameObject bulletPrefab;
    public ammo ammoScript;

    [Header("Animation")]
    public Animator animator;

    [Header("UI")]
    public TextMeshProUGUI ammoText;
    public GameObject Kill;
    [Header("Audio")]
    public AudioClip lose_sound;
    public AudioClip punchSound;
    public AudioClip gunSound;
    public AudioClip punch2Sound;
    public GameObject lose_panel;
    GameManager gameManager;
    [SerializeField] GameObject winpanel;
private AudioSource audioSource;
    [Header("Settings")]
    float fireRate = 1f;
    int ammo = 0;
    bool have_gun = false;

    private CharacterController controller;
    private float xRotation = 0f;
    private float yVelocity = 0f;


    void Start()
    {
        
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        audioSource = GetComponent<AudioSource>();
        ammo = ammoScript.ammoamount;

        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
    }
bool isDead = false;

    void Update()
    {
        if (isDead) return;
        game_speed(0.2f);

        
       

        if (fireRate > 0f)
        {
            fireRate -= Time.deltaTime;
        }

        move_and_camera();
        camera_raycast();
        gun_hand();
    }
bool move_active = false;

public void restart_game()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void next_level()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void main_menu()
    {
        SceneManager.LoadScene("MainMenu");
    }
void game_speed(float time)
    {
        Time.timeScale = time;
    }
    void move_and_camera()
    {
        // Camera Rotation
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;

        transform.Rotate(0f, mouseX, 0f);


        // Movement
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");


        Vector3 move = (transform.right * x + transform.forward * z) * speed;
        if (x != 0 || z != 0)
        {
            move_active = true;
        }
        else
        {
            move_active = false;
            
        }

if (move_active)
        {
            game_speed(1f);
        }
        else
        {
            game_speed(0.3f);
        }
        // Gravity
        if (controller.isGrounded && yVelocity < 0)
        {
            yVelocity = -2f;
        }


        // Jump
        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            yVelocity = jumpForce;
        }

        yVelocity += gravity * Time.deltaTime;

        move.y = yVelocity;

        controller.Move(move * Time.deltaTime);
    }

public void take_damage()
{
    if (isDead) return;

    isDead = true;

    game_speed(1f);

    controller.enabled = false;
    lose_panel.SetActive(true);

    Kill.GetComponent<Animation>().Play("lose");

    audioSource.PlayOneShot(lose_sound);

    Cursor.lockState = CursorLockMode.None;
}
    void gun_hand()
    {
        


        // Without Gun
        if (!have_gun)
        {
            ammoText.text = "";
            animator.SetBool("have_gun", false);

            weapon.SetActive(false);


            // Left Punch
            if (Input.GetMouseButtonDown(0) && fireRate <= 0f)
            {
                game_speed(1f);
                fireRate = 1f;
                audioSource.clip = punchSound;
                audioSource.Play();

                animator.SetTrigger("L");

                punch_attack();
            }


            // Right Punch
            if (Input.GetMouseButtonDown(1) && fireRate <= 0f)
            {
                game_speed(1f);
                
                fireRate = 1f;
                audioSource.clip = punch2Sound;
                audioSource.Play();
                animator.SetTrigger("R");

                punch_attack();
            }

            return;
        }


        // With Gun
        if (have_gun)
        {
            ammoText.text = ammo.ToString() + "/ 0";

            animator.SetBool("have_gun", true);

            weapon.SetActive(true);


            // Shoot
            if (Input.GetMouseButtonDown(0))
            {
                

                if (bulletPrefab != null && firePoint != null && ammo > 0)
                {
                    if (fireRate <= 0f)
                    {
                        game_speed(1f);
                        audioSource.clip = gunSound;
                        audioSource.Play();
                        ammo--;
                        fireRate = 1f;

                        animator.SetTrigger("shoot");

                        GameObject droppedGun = Instantiate(
                            bulletPrefab,
                            firePoint.position,
                            firePoint.rotation * Quaternion.Euler(0f, 180f, 0f)
                        );

                        droppedGun.GetComponent<Rigidbody>().linearVelocity =
                            droppedGun.transform.forward * 20f;
                    }
                }


                // Drop Gun When Ammo Ends
                if (ammo <= 0)
                {
                    game_speed(1f);
                    have_gun = false;

                    GameObject droppedGun = Instantiate(
                        Gun,
                        firePoint.position,
                        firePoint.rotation
                    );

                    droppedGun.GetComponent<ammo>().off_ran = true;
                    droppedGun.GetComponent<ammo>().ammoamount = 0;

                    Rigidbody rb = droppedGun.GetComponent<Rigidbody>();

                    if (rb != null)
                    {
                        rb.AddForce(transform.forward * 0.5f, ForceMode.Impulse);

                        rb.AddTorque(
                            Random.insideUnitSphere * 5f,
                            ForceMode.Impulse
                        );
                    }
                }
            }
        }
    }


    // Punch Attack
void punch_attack()
{
    RaycastHit hit;

    float radius = 0.4f;
    float distance = 1.5f;

    if (Physics.SphereCast(
        playerCamera.position,
        radius,
        playerCamera.forward,
        out hit,
        distance))
    {
        if (hit.collider.CompareTag("Enemy"))
        {
            Enemy_wepon enemy = hit.collider.GetComponentInParent<Enemy_wepon>();

            if (enemy != null)
                enemy.death_enemy();
        }
        else if (hit.collider.CompareTag("Enemy_follow"))
        {
            AI enemy = hit.collider.GetComponentInParent<AI>();

            if (enemy != null)
                enemy.death_enemy();
        }
    }
}


    // Enable Kill Collider
    IEnumerator Delay()
    {
        BoxCollider boxCollider = Kill.GetComponent<BoxCollider>();

        if (boxCollider.enabled != true)
        {
            boxCollider.enabled = true;

        }

        yield return new WaitForSeconds(0.8f);


        boxCollider.enabled = false;
    }


    // Gun Pickup
    void camera_raycast()
    {
         interact_text.SetActive(false);
        RaycastHit hit;

        if (Physics.Raycast(
            playerCamera.position,
            playerCamera.forward,
            out hit,
            5f))
        {

            if (hit.collider.CompareTag("Gun"))
            {
                interact_text.SetActive(true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    ammo += hit.collider.GetComponent<ammo>().ammoamount;


                    Destroy(hit.collider.gameObject);

                    have_gun = true;
                }
            }
        }
    }
}
