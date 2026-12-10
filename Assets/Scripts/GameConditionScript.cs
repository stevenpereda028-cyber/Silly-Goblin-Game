using System;
using UnityEngine;

public class GameConditionScript : MonoBehaviour
{
    //Personal variables
    
    public float SpawnDelay = 5f;

    //For unity
    public Transform SpawnerLeft;
    public Transform SpawnerRight;
    public GameObject GoblinPrefab;
    public static event Action GoblinDeath;

    void Start()
    {
        
    }


    void Update()
    {
        
    }

    public void Death()
    {
        GoblinDeath?.Invoke();
    }
}
