using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class GoblinScript : MonoBehaviour
{   
    //For Unity
    public Rigidbody2D RB;
    public SpriteRenderer SR;
    public Collider2D Coll;
    public TextMeshPro KillCount;

    //Personal Variables
    public float Speed = 5f;
    public float Stun = 0f;
    public int HP = 2;
   
    void Start()
    {
        //UpdateCount();
    }

    void Update()
    {
        if (Stun > 0)
        {
            //Stun timer counts down
            Stun -= Time.deltaTime;
            
            //Change color to indicate stun and damge taken
            if (Stun > 0)
                SR.color = Color.gray;
            else //But if enough time passed, make me not stunned-looking
                SR.color = Color.white;
            //Don't run any of the code below, because I'm stunned
            return;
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
            //Direction to be thrown [WIP]


            //Vector2 vel = new Vector2(5, 5);
            ////If the monster's to my right, throw me left
            //if (other.transform.position.x > transform.position.x)
            //    vel.x *= -1;
            ////And toss me
            //RB.AddForce(vel, ForceMode2D.Impulse);
        }

        if (HP <= 0)
        {
            Destroy(gameObject);
            //UpdateCount();
        }
    }

    /*public void UpdateCount()
    {
        KillCount.text = "Goblins Slain: " + Kills;
    }*/

}
