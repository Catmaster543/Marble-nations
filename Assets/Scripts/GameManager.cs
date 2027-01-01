using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Scene references")]
    public Camera mainCamera;
    public Arena[] arenas;
    public GameObject[] armiesObjs;

    bool checkArmyCounts = false;
    Army army1;
    Army army2;

    Arena selectedArena;
    void Start()
    {
        mainCamera = Camera.main;
        armiesObjs = GameObject.FindGameObjectsWithTag("Army");
    }

    void Update()
    {
        if (checkArmyCounts)
        {
            if (army1.marbles.Count == 0 || army2.marbles.Count == 0)
            {
                checkArmyCounts = false;
                if (army1.marbles.Count == 0)
                {
                    Destroy(army1.gameObject);
                    army1 = null;
                }
                else if (army2.marbles.Count == 0)
                {
                    Destroy(army2.gameObject);
                    army2 = null;
                }
                EndBattle();
            }
        }
    }

    public void StartBattle(Army army1, Army army2)
    {
        Debug.Log("Starting battle");
        int rng = Random.Range(0, arenas.Length);
        arenas[rng].UseArena();
        selectedArena = arenas[rng];
        army1.inBattle = true;
        army2.inBattle = true;
        foreach (GameObject obj in armiesObjs)
        {
            if (obj != null)
            {
                Army army = obj.GetComponent<Army>();
                army.SleepNSave();
            }
        }
        army1.SpawnArmy(arenas[rng].spawnArea1);
        army2.SpawnArmy(arenas[rng].spawnArea2);

        checkArmyCounts = true;
        this.army1 = army1;
        this.army2 = army2;
    }

    public void EndBattle()
    {
        Debug.Log("Ending battle");
        if (army1 != null)
        {
            army1.inBattle = false;
            army1.DeSpawnArmy();
        }
        if (army2 != null)
        {
            army2.inBattle = false;
            army2.DeSpawnArmy();
        }
        selectedArena.arenaCamera.gameObject.SetActive(false);
        mainCamera.gameObject.SetActive(true);
        selectedArena = null;
        foreach (GameObject obj in armiesObjs)
        {
            if (obj != null)
            {
                Army army = obj.GetComponent<Army>();
                army.WakeUpAndMove();
            }
        }
    }
}
