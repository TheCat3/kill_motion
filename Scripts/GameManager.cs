using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int enemys_killed = 5;
    public GameObject winpanel;
    public bool gameOver = false;


    // Update is called once per frame
    void Update()
    {
        if (enemys_killed <= 0)
        {
            winpanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
