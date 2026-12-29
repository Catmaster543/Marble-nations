using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Scene references")]
    public Camera mainCamera;
    public Arena[] arenas;

    void Start()
    {
        mainCamera = Camera.main;
        
    }

    void Update()
    {
        
    }

    public void StartBattle(Army army1, Army army2)
    {
        Debug.Log("Starting battle");
        int rng = Random.Range(0, arenas.Length);
        arenas[rng].UseArena();
        army1.inBattle = true;
        army2.inBattle = true;
        army1.rb.Sleep();
        army1.SpawnArmy(arenas[rng].spawnArea1);
        army2.rb.Sleep();
        army2.SpawnArmy(arenas[rng].spawnArea2);
    }
}
