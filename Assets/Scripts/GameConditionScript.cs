using UnityEngine;

public class GameConditionScript : MonoBehaviour
{
    //Personal variables
    public float CurrentGameTime;
    public float MaxTimeReduction = 0.5f;
    public float MaximumDelayLeft = 5f;
    public float MinimumDelayLeft = 0.5f;
    public float CurrentDelayLeft;
    public float MaximumDelayRight = 5f;
    public float MinimumDelayRight = 0.5f;
    public float CurrentDelayRight;

    //For unity
    public GameObject GoblinPrefab;
    public Transform SpawnerLeft;
    public Transform SpawnerRight;

    void Start()
    {
        
    }


    void Update()
    {
        //Spawner will count down
        CurrentDelayLeft -= Time.deltaTime;
        //When it hits 0, it will spawn a goblin at this particular point
        if (CurrentDelayLeft <= 0)
        {
            //Reset it randomly so enemies spawn at different times
            

            //Spawn an enemy at the designated position
            Instantiate(GoblinPrefab, SpawnerLeft.position, SpawnerLeft.rotation);

            //Make the maximum delay get reduced as time passes
            //if (Random.Range(0, 1f) < 0.5f)
        }

        //Spawner will count down
        CurrentDelayRight -= Time.deltaTime;
        //When it hits 0, it will spawn a goblin at this particular point
        if (CurrentDelayRight <= 0)
        {
            //Reset it randomly so enemies spawn at different times


            //Spawn an enemy at the designated position
            Instantiate(GoblinPrefab, SpawnerRight.position, SpawnerRight.rotation);

            //Make the maximum delay get reduced as time passes
            //if (Random.Range(0, 1f) < 0.5f)
        }
    }
}
