using UnityEngine;

public class ammo : MonoBehaviour
{
    public int ammoamount =0;
    public bool off_ran = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!off_ran){
        ammoamount = Random.Range(1, 3);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
