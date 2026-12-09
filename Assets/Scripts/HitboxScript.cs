using UnityEngine;
using UnityEngine.InputSystem;

public class HitboxScript : MonoBehaviour
{
    //Personal Variables
    public float HBD = 0.10f;

    void Start()
    {
        
    }

    
    void Update()
    {
        HBD -= Time.deltaTime;
        if (HBD <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
