using System.Collections.Generic;
using UnityEngine;

public class CoinSpawnManager : MonoBehaviour
{
    #region Private Variables
    List<CollectableBaseClass> SpawnedObjects = new List<CollectableBaseClass>();
    private float spawnTimer=0.0f;
    float SpawnTime;
    private float CollectableSpeed;
    #endregion

    #region Public Variables
    public static CoinSpawnManager Instance;
    public GameObject CoinPrefab;

    public ObjectPoolingClass ObjectPool;
    public List<SpawnLocationScript> SpawnLocations;
  
    public int SpawnAmount;
 

    public Vector2 SpawnTimeRange;

    #endregion

    #region Base Functions

    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitialsePool();
        CollectableSpeed = ObstacleManager.Instance.ObstacleSpeed;
        SpawnTime = SpawnTimeRange.x;
    }

    // Update is called once per frame
    void Update()
    {
        if(GameplayManager.Instance.CurrentState == GameplayManager.GameState.Gameplay)
            SpawnMechanism();
    }
    #endregion

    #region Script Functions


    public void DespawnCollectable(CollectableBaseClass collectable)
    {
        collectable.gameObject.SetActive(false);
        SpawnedObjects.Remove(collectable);
    }
    private void SpawnMechanism()
    {

        if (spawnTimer >= SpawnTime)
        {


            SpawnCollectable(0);
            spawnTimer = 0f;
            SpawnTime = UnityEngine.Random.Range(SpawnTimeRange.x, SpawnTimeRange.y);
        }
        else
            spawnTimer += TimeManager.Instance.DeltaTime;

    }

    private SpawnLocationScript GetAvailableLocation(int iterations)
    {
        int diceRoll = Random.Range(0, SpawnLocations.Count);

        for (int i = diceRoll; i < SpawnLocations.Count; ++i)
        {
            if (SpawnLocations[i].IsAvailable)
                return SpawnLocations[i];
        }
        if (iterations > 10)
            return SpawnLocations[0];

        iterations++;
        return GetAvailableLocation(iterations);
    }
    private Vector2 GetRandomPoint(BoxCollider2D box)
    {

        Vector2 extents = box.size * 0.5f;

        Vector2 localPoint = new Vector2(
            Random.Range(-extents.x, extents.x),
            Random.Range(-extents.y, extents.y)
        );

        localPoint += box.offset;

        return box.transform.TransformPoint(localPoint);
    }
    private void SpawnCollectable(int ID =0)
    {
        var newObj = ObjectPool.GetActiveObject(ID);

        if (newObj != null)
        {
            CollectableBaseClass newCoin = newObj.GetComponent<CollectableBaseClass>();
            BoxCollider2D newCollider = GetAvailableLocation(0).GetComponent<BoxCollider2D>();

            Vector2 newLoc = GetRandomPoint(newCollider);
            newObj.transform.position = new Vector3(newLoc.x, newLoc.y, newCollider.transform.position.z);
            newObj.transform.rotation = Quaternion.identity;
            newObj.gameObject.SetActive(true);

            Rigidbody2D rb = newObj.gameObject.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.left * CollectableSpeed;
            SpawnedObjects.Add(newCoin);
        }


    }
    private void InitialsePool()
    {
        ObjectPool.SetupObjectPool(0, CoinPrefab, SpawnAmount);
    }

    #endregion
}
