using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Army : MonoBehaviour
{
    public Rigidbody2D rb;

    [Header("References")]
    [SerializeField] public TextMeshProUGUI countText;

    [Header("Scene references")]
    [SerializeField] GameManager gameManager;

    [Header("Live references")]
    public List<Marble> marbles = new List<Marble>();
    public bool inBattle = false;
    public bool townArmy = false;

    [Header("Settings")]
    public Team team;
    public Color armyColor;
    [SerializeField] List<GameObject> defaultArmy = new List<GameObject>();

    Vector2 lastVelocity;
    
    void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2((Random.value - 0.5f), (Random.value - 0.5f)).normalized * 1.5f;

        if (team == null)
        {
            Debug.LogError($"Team of {name} is not set!");
        }

        armyColor = team.color;
        GetComponent<SpriteRenderer>().color = armyColor;

        foreach (GameObject obj in defaultArmy)
        {
            GameObject instObj = Instantiate(obj, transform);
            instObj.SetActive(false);
            Marble instMarble = instObj.GetComponent<Marble>();
            instMarble.color = armyColor;
            instMarble.army = this;
            marbles.Add(instMarble);
        }
    }
    
    void Update()
    {
        countText.text = marbles.Count.ToString();
    }

    public void WakeUpAndMove()
    {
        rb.WakeUp();
        rb.linearVelocity = lastVelocity;
        rb.angularVelocity = 0;
    }

    public void SleepNSave()
    {
        lastVelocity = rb.linearVelocity;
        rb.Sleep();
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject.tag == "Army" && !inBattle && !townArmy)
        {
            gameManager.StartBattle(this, collision.collider.gameObject.GetComponent<Army>());
        }
    }

    public void SpawnArmy(GameObject spawnArea)
    {
        foreach (Marble marble in marbles)
        {
            marble.transform.position = spawnArea.transform.position;
            marble.Spawn();
        }
    }

    public void DeSpawnArmy()
    {
        foreach (Marble marble in marbles)
        {
            marble.gameObject.SetActive(false);
        }
    }
}
