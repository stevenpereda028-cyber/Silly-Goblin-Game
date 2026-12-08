using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerControlScript : MonoBehaviour
{
    //Personal variables
    public float Speed = 5;
    public float JumpHeight = 10;
    public float JumpDelay = 1.5f;
    public float Gravity = 3;
    public float Hit = 0;
    public bool OnGround = false;
    public int HP = 3;
    public int Kills = 0;

    //Components for Unity
    public Transform T;
    public SpriteRenderer SR;
    public Rigidbody2D RB;
    public Collider2D Coll;
    public TextMeshPro Health;
    public TextMeshPro KillCount;


    void Start()
    {
        RB.gravityScale = Gravity;
    }

    
    void Update()
    {
        Vector2 vel = RB.linearVelocity;

        if (Keyboard.current.dKey.isPressed)
        { 
            //If I hit right, move right
            vel.x = Speed;
        }
        else if (Keyboard.current.aKey.isPressed)
        { 
            //If I hit left, move right
            vel.x = -Speed;
        }
        else
        {  //If I hit neither, come to a stop
            vel.x = 0;
        }


        //If I hit SpaceBar and can jump,only after grounded and timer is up
        JumpDelay += Time.deltaTime;
        if (Keyboard.current.spaceKey.wasPressedThisFrame && CanJump() && JumpDelay >= 1.5f)
        { 
            vel.y = JumpHeight;
            JumpDelay = 0f;
        }

        //Here I actually feed the Rigidbody the movement I want
        RB.linearVelocity = vel;


        //Limiting play space to 30 and -30 X Axis

        if (T.position.x < -30f)
        {
            Vector3 pos = T.position;
            pos.x = -30f;
            T.position = pos;
        }
        if (T.position.x > 30f)
        {
            Vector3 pos = T.position;
            pos.x = 30f;
            T.position = pos;
        }



    }


    public bool CanJump()
    {
        return OnGround;
    }



    private void OnCollisionEnter2D(Collision2D other)
    {  
        //If I collide with something solid, mark me as being on the ground
        OnGround = true;

        //If what I hit was an enemy. . .
        GoblinScript Attacked = other.gameObject.GetComponent<GoblinScript>();
        if (Attacked != null)
        {
           HP--;
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        //If I stop touching something solid, mark me as not being on the ground
        OnGround = false;
    }

    public void 
        UpdateCount()
    {
        KillCount.text = "Goblins Slain;" + Kills;
    }

}