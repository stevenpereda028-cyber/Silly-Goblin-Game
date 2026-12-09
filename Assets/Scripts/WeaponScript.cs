using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.InputSystem;


public class WeaponScript : MonoBehaviour
{
    //Personal variables
    public float AttackDelay = 1f;
    public float HD = 0.25f;

    //For Unity
    public Transform WpnD;
    public GameObject SHB;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //If Player hits E key, will Attack, Only after timer is up
        AttackDelay += Time.deltaTime;
        if (Keyboard.current.eKey.isPressed && AttackDelay >= 1f)
        {
            //Send attack signal
            swing();
            //Attack cooldown
            AttackDelay = 0f;
        }
    }

    void swing()
    {
        Instantiate(SHB, WpnD.position, WpnD.rotation);

        HD -= Time.deltaTime;
        if (HD >= 0f)
        {
            Destroy(gameObject);
        }
    }
}