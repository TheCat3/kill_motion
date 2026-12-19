using UnityEngine;
using UnityEngine.SceneManagement;

public class menu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
public void start_game()
    {
        SceneManager.LoadScene("Level1");
    }
}
