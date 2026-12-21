using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    #region Private Variables

    [SerializeField] ObstacleDataSO ObstacleDataReference;
     List<ObstacleBaseClass> SpawnedObjects = new List<ObstacleBaseClass>();
    private float spawnTimer;
    [SerializeField] float SpawnTime;
    private float totalChances =0f;

    #endregion

    #region Public Variables
    public ObjectPoolingClass ObstaclePool;
    public static ObstacleManager Instance;
    public Transform StartPoint;
  
    public int SpawnAmount;

    public Vector2 SpawnTimeRange;
 

    public float ObstacleSpeed;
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
        InitialisePool();
        SpawnTime = SpawnTimeRange.x;
    }

    // Update is called once per frame
    void Update()
    {
        if(GameplayManager.Instance.CurrentState == GameplayManager.GameState.Gameplay)
            SpawnMechanism();
    }
    #endregion

    #region Manager Functions

    public ObstacleData GetData(ObstacleBaseClass.ObstacleType obstacleType) => ObstacleDataReference?.GetObstacleData(obstacleType);

    private void SpawnMechanism()
    {

        if (spawnTimer >= SpawnTime)
        {
           

            SpawnObstacle(GetRandomSpawn());
            spawnTimer = 0f;
            SpawnTime = UnityEngine.Random.Range(SpawnTimeRange.x, SpawnTimeRange.y);
        }
        else
            spawnTimer += TimeManager.Instance.DeltaTime;

    }
    private ObstacleBaseClass.ObstacleType GetRandomSpawn()
    {
   
        float diceRoll = UnityEngine.Random.Range(0f, 1f);
        float cumulative = 0f;
        foreach (var obstacle in ObstacleDataReference.ObstacleDataList)
        {
            cumulative += obstacle.Probability/totalChances;
            if (diceRoll < cumulative)
            {
                return obstacle.Type;

            }
        }
       
        return ObstacleBaseClass.ObstacleType.Ground;
    }
    private void SpawnObstacle(ObstacleBaseClass.ObstacleType type)
    {
        var newObj = ObstaclePool.GetActiveObject((int)type);

        
        if (newObj != null)
        {
            ObstacleBaseClass newObstacle = newObj.GetComponent<ObstacleBaseClass>();
            if (newObstacle == null)
            {
                Debug.LogError("Obstacle Base Class Not Found!");
                return;
            }

            ObstacleData ObjData = GetData(type);
            float newSpawnHeight = UnityEngine.Random.Range(ObjData.SpawnHeight.x, ObjData.SpawnHeight.y);
            if (type == ObstacleBaseClass.ObstacleType.Flying)
            {
                if (UnityEngine.Random.Range(0, 2) == 0)
                    newSpawnHeight = ObjData.SpawnHeight.x;
            }
            newObj.transform.position = new Vector3(StartPoint.position.x,StartPoint.position.y +newSpawnHeight, StartPoint.position.z);
            newObj.transform.rotation = Quaternion.identity;
            newObj.gameObject.SetActive(true);

            Rigidbody2D rb = newObj.gameObject.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.left * ObstacleSpeed;
            SpawnedObjects.Add(newObstacle);


        }
        else
        {
            var ObstacleData = ObstacleDataReference.GetObstacleData(type);
            ObstaclePool.SetupObjectPool((int)type, ObstacleData.ObstaclePrefab, SpawnAmount);
            SpawnObstacle(type);
        }
    }

    public void DespawnObstacle(ObstacleBaseClass obj)
    {
        obj.gameObject.SetActive(false);
        SpawnedObjects.Remove(obj);
    }
    
    private void InitialisePool()
    {
        float probCheck = 0;
        SpawnedObjects.Clear();

        foreach (var obstacle in ObstacleDataReference.ObstacleDataList)
        {
            ObstaclePool.SetupObjectPool((int)obstacle.Type, obstacle.ObstaclePrefab, SpawnAmount);
            probCheck += obstacle.Probability;
        }

        totalChances = probCheck;
    }


    #endregion
}
