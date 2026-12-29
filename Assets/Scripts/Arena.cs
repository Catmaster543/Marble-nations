using UnityEngine;

public class Arena : MonoBehaviour
{
    [Header("Scene references")]
    [SerializeField] GameManager gameManager;

    [Header("Shared references")]
    public Camera arenaCamera;
    public GameObject spawnArea1;
    public GameObject spawnArea2;

    void Start()
    {
        arenaCamera = GetComponentInChildren<Camera>();
        arenaCamera.gameObject.SetActive(false);
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        
    }

    public void UseArena()
    {
        gameManager.mainCamera.gameObject.SetActive(false);
        arenaCamera.gameObject.SetActive(true);
    }
}
