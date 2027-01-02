using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class Town : MonoBehaviour
{
    [Header("Core values")]
    public Team team;
    public Army army;

    [Header("References")]
    public TextMeshProUGUI countText;

    [Header("Scene references")]
    GameManager gameManager;

    [Header("Settings")]
    public GameObject localMarblePrefab;
    public float spawnPause;
    public bool pauseSpawning;

    // Live values
    float clocker;

    void Start()
    {
        army = gameObject.AddComponent<Army>();
        army.armyColor = Color.white;
        army.countText = countText;
        army.team = team;
        army.townArmy = true;

        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (clocker <= spawnPause && !army.inBattle && !pauseSpawning)
        {
            clocker += Time.deltaTime;
        }
        else if (!army.inBattle && !pauseSpawning)
        {
            clocker = 0;
            GameObject newMarble = Instantiate(localMarblePrefab, this.transform);
            newMarble.SetActive(false);
            Marble instMarble = newMarble.GetComponent<Marble>();
            instMarble.color = team.color;
            instMarble.army = army;
            army.marbles.Add(instMarble);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Army")
        {
            Army collidingArmy = collision.collider.GetComponent<Army>();
            Debug.Log($"Colliding army team: {collidingArmy.team}, town's team: {team}");
            if (collidingArmy.team == team)
            {
                int countToTransfer = (int)math.round(army.marbles.Count / 2);
                if (countToTransfer > 1)
                {
                    foreach (Marble marble in army.marbles)
                    {
                        if (countToTransfer > 0)
                        {
                            countToTransfer--;
                            collidingArmy.marbles.Add(marble);
                            army.marbles.Remove(marble);
                        }
                    }
                }
            }
            else if (army.marbles.Count > 3)
            {
                gameManager.StartBattle(army, collidingArmy, this);
            }
            else
            {
                team = collidingArmy.team;
            }
        }
    }

    public void ChangeTeam(Team team)
    {
        this.team = team;
        army.armyColor = team.color;
        army.team = team;
    }
}
