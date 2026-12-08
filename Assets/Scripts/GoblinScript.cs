using UnityEngine;

public class GoblinScript : MonoBehaviour
{   
    //For Unity
    public Rigidbody2D RB;
    public SpriteRenderer SR;

    //Personal Variables
    public float Speed = 5;
    public float Stun = 0;
    public int HP = 3;
   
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
                SR.color = Color.gray;
            else //But if enough time passed, make me not stunned-looking
                SR.color = Color.white;
            //Don't run any of the code below, because I'm stunned
            return;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        //If I collide with something solid, mark me as being on the ground
        

        //If what I hit was an enemy. . .
        PlayerControlScript Attacked = other.gameObject.GetComponent<PlayerControlScript>();
        if (Attacked != null)
        {
            //Take damge on hit
            HP--;
            //Stun duration
            Stun = 0.75f;
            //Direction to be thrown
            Vector2 vel = new Vector2(5, 5);
            //If the monster's to my right, throw me left
            if (other.transform.position.x > transform.position.x)
                vel.x *= -1;
            //And toss me
            RB.AddForce(vel, ForceMode2D.Impulse);
        }
    }
}
