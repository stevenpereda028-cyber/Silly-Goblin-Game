using TMPro;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using Unity.VisualScripting;
using System;

public class GoblinScript : MonoBehaviour
{   
    //For Unity
    public Rigidbody2D RB;
    public SpriteRenderer SR;
    public Collider2D Coll;


    //Personal Variables
    public float Speed = 5f;
    public float Stun = 0f;
    public int HP = 2;
    
   
    void Start()
    {
     
    }

    void Update()
    {
        if (Stun > 0)
        {
            //Stun timer counts down
            Stun -= Time.deltaTime;
            
            //Change color to indicate stun and damge taken
            if (Stun > 0)
                SR.color = Color.red;
            else //But if enough time passed, make me not stunned-looking
                SR.color = Color.white;
            //stun halts all other behaviors, so you don't get hit after dealing damage
            return;
        }
       
        if (HP <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        //If what Goblin was hit by was a Sword HitBox
        HitboxScript Attacked = other.gameObject.GetComponent<HitboxScript>();
        if (Attacked != null)
        {
            //Take damge on hit
            HP--;
            //Stun duration
            Stun = 0.65f;
        }
    }

    
}
