using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    #region Private Variables

    [SerializeField] ObstacleDataSO ObstacleDataReference;
    #endregion

    #region Public Variables
    public static ObstacleManager Instance;
    public Transform StartPoint;
    public Transform EndPoint;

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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    #endregion

    #region Manager Functions

    public ObstacleData GetData(ObstacleBaseClass.ObstacleType obstacleType) => ObstacleDataReference?.GetObstacleData(obstacleType);



    #endregion
}
