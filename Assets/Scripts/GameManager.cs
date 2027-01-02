using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Scene references")]
    public Camera mainCamera;
    public Arena[] arenas;
    public List<GameObject> armiesObjs = new();
    List<Town> towns = new();

    bool checkArmyCounts = false;
    Army army1;
    Army army2;

    Arena selectedArena;

    Town battleTown;
    void Start()
    {
        mainCamera = Camera.main;

        GameObject[] armiesF = GameObject.FindGameObjectsWithTag("Army");
        foreach (GameObject obj in armiesF)
        {
            armiesObjs.Add(obj);
        }

        GameObject[] townsF = GameObject.FindGameObjectsWithTag("Town");
        foreach (GameObject obj in townsF)
        {
            towns.Add(obj.GetComponent<Town>());
        }
    }

    void Update()
    {
        if (checkArmyCounts)
        {
            if (army1.marbles.Count == 0 || army2.marbles.Count == 0)
            {
                checkArmyCounts = false;
                EndBattle();
            }
        }
    }

    public void StartBattle(Army army1, Army army2, Town town = null)
    {
        Debug.Log("Starting battle");
        battleTown = town;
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

        foreach (Town lTown in towns)
        {
            lTown.pauseSpawning = true;
        }

        checkArmyCounts = true;
        this.army1 = army1;
        this.army2 = army2;
    }

    public void EndBattle()
    {
        Debug.Log($"Ending battle!, army1 marbles: {army1.marbles.Count}, army2 marbles: {army2.marbles.Count}");
        if (army2.marbles.Count == 0)
        {
            Debug.Log($"Disabling army 2: {army2.name}");
            army1.inBattle = false;
            army1.DeSpawnArmy();
            if (army2.townArmy)
            {
                army2.inBattle = false;
                army2.gameObject.GetComponent<Town>().ChangeTeam(army1.team);
            }
            else
            {
                armiesObjs.Remove(army2.gameObject);
                Destroy(army2.gameObject);
            }
        }
        if (army1.marbles.Count == 0)
        {
            Debug.Log($"Disabling army 1: {army1.name}");
            army2.inBattle = false;
            army2.DeSpawnArmy();
            if (army1.townArmy)
            {
                army1.inBattle = false;
                army1.gameObject.GetComponent<Town>().ChangeTeam(army2.team);
            }
            else
            {
                armiesObjs.Remove(army1.gameObject);
                Destroy(army1.gameObject);
            }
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

        foreach (Town town in towns)
        {
            town.pauseSpawning = false;
        }
    }
}
