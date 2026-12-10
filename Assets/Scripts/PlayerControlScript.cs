using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerControlScript : MonoBehaviour
{
    //Personal variables
    public float Speed = 8f;
    public float JumpForce = 20f;
    public float JumpDelay = 1.25f;
    public float AttackDelay = 1f;
    public float HD = 0.25f;
    public float Gravity = 5;
    public bool OnGround = false;
    public int HP = 10;
    public int Kills = 0;
    

    //Components for Unity
    public Transform T;
    public Transform WpnD;
    public SpriteRenderer SR;
    public Rigidbody2D RB;
    public Collider2D Coll;
    public TextMeshPro Health;
    public TextMeshPro KillCount;
    public GameObject SHB;
    GoblinScript GoblinDeath;

    void Start()
    {
        RB.gravityScale = Gravity;
        UpdateHealth();
        UpdateCounter();
    }

    
    void Update()
    {
        //Player controls
        Vector2 vel = RB.linearVelocity;

        if (Keyboard.current.dKey.isPressed)
        { 
            //If I hit D key, move right
            vel.x = Speed;
        }
        else if (Keyboard.current.aKey.isPressed)
        { 
            //If I hit A key, move right
            vel.x = -Speed;
        }
        else
        {  //If I hit neither, come to a stop
            vel.x = 0;
        }

        //If Player hit SpaceBar, will jump, only after grounded and timer is up
        JumpDelay += Time.deltaTime;
        if (Keyboard.current.spaceKey.wasPressedThisFrame && CanJump() && JumpDelay >= 1.25f)
        { 
            //Initiate jump
            vel.y = JumpForce;
            //Jump cooldown set
            JumpDelay = 0f;
        }

        RB.linearVelocity = vel;

        //If Player hits E key, will Attack, Only after timer is up
        AttackDelay += Time.deltaTime;
        if (Keyboard.current.eKey.isPressed && AttackDelay >= 0.75f)
        {
            //Send attack signal
            swing();
            //Attack cooldown
            AttackDelay = 0f;
        }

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

    void swing()
    {
        Instantiate(SHB, WpnD.position, WpnD.rotation);
    }

    //Checks OnCollision Enter/Exit to see what state the player is in [On ground or Not]
    public bool CanJump()
    {
        return OnGround;
    }

    void GoblinDeath()
    {
        //If Goblin dies
        GoblinScript GoblinDeath = gameObject.GetComponent<GoblinScript>();
        if (GoblinDeath != null)
        {
            Kills++;
            UpdateCounter();
        }
    }

    //Collision interaction with Goblins and Ground
    private void OnCollisionEnter2D(Collision2D other)
    {
        GameConditionScript Grounded = other.gameObject.GetComponent<GameConditionScript>();
        if (Grounded != null)
        {
            OnGround = true;
        }

        //If what I collided was a Goblin
        GoblinScript Attacked = other.gameObject.GetComponent<GoblinScript>();
        if (Attacked != null)
        {
            //Lose 1 HP
            HP--;
            //Recoil from attack

            //Update current HP
            UpdateHealth();
        }

    }


    private void OnCollisionExit2D(Collision2D other)
    {
        //If I stop touching something solid, mark me as not being on the ground
        GameConditionScript Grounded = other.gameObject.GetComponent<GameConditionScript>();
        if (Grounded != null)
        {
            OnGround = false;
        }
    }

    public void UpdateHealth()
    {
        Health.text = "HP: " + HP;
    }

    public void UpdateCounter()
    {
        KillCount.text = "Goblins Slain: " + Kills;
    }
}