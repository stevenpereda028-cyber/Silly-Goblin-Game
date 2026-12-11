using UnityEngine;

public class GameConditionScript : MonoBehaviour
{
    //Personal variables
    public float CurrentGameTime = 0;
    public float Breakpoint = 45f;
    public float MaximumDelayLeft = 5f;
    public float MinimumDelayLeft = 0.5f;
    public float CurrentDelayLeft = 5;
    public float MaximumDelayRight = 5f;
    public float MinimumDelayRight = 0.5f;
    public float CurrentDelayRight = 5;

    //For unity
    public GameObject GoblinPrefab;
    public Transform SpawnerLeft;
    public Transform SpawnerRight;

    void Start()
    {
        ResetTimerL();
        ResetTimerR();
    }


    void Update()
    {   
        //Set counter for game time, it counts up
        CurrentGameTime += Time.deltaTime;

        if (CurrentGameTime >= Breakpoint)
        {
            //Shorts maximum delay for left spawner
            MaximumDelayLeft = Mathf.Max(MinimumDelayLeft, MaximumDelayLeft - 0.5f * Time.deltaTime);
            //Shorts maximum delay for right spawner
            MaximumDelayRight = Mathf.Max(MinimumDelayRight, MaximumDelayRight - 0.5f * Time.deltaTime);
            //Updates next breakpoint to later shorten delays again
            Breakpoint += 45f;

        }

        //Spawner will count down
        CurrentDelayLeft -= Time.deltaTime;
        //When it hits 0 at the least, it will spawn a goblin at this particular point
        if (CurrentDelayLeft < 0)
        {
            //Spawn an enemy at the designated position
            Instantiate(GoblinPrefab, SpawnerLeft.position, SpawnerLeft.rotation);
            if (CurrentDelayLeft <= 0)
            {
                //So infinite don't spawn
                ResetTimerL();
            }
        }

        //Spawner will count down
        CurrentDelayRight -= Time.deltaTime;
        //When it hits 0 at the least, it will spawn a goblin at this particular point
        if (CurrentDelayRight < 0)
        {
            //Spawn an enemy at the designated position
            Instantiate(GoblinPrefab, SpawnerRight.position, SpawnerRight.rotation);
            if (CurrentDelayRight <= 0)
            {
                //So infinite don't spawn
                ResetTimerR();
            }
        }
    }

    void ResetTimerL()
    {
        //Reset it randomly so enemies spawn at different times
        CurrentDelayLeft = Random.Range(MinimumDelayLeft, MaximumDelayLeft);
    }

    void ResetTimerR()

    {
        //Reset it randomly so enemies spawn at different times
        CurrentDelayLeft = Random.Range(MinimumDelayLeft, MaximumDelayLeft);
    }
}
