using System.Runtime.Serialization;
using UnityEngine;

public class ObstacleBaseClass : MonoBehaviour
{
    public ObstacleType Type;
    public bool IsBounceable {  get; private set; }
    public float SpawnHeight { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
   protected void Start()
   {
        InitializeObstacleData();
   }


    protected void InitializeObstacleData()
    {
        ObstacleData newData = ObstacleManager.Instance.GetData(Type);
        IsBounceable = newData.IsBounceable;
        SpawnHeight = newData.SpawnHeight;
        
    }




    public void OnTriggerEnter2D(Collider2D collision) 
    { 
        if (collision.gameObject.layer == GameConstants.Layers.DESPAWN_LAYER)
        {
            ObstacleManager.Instance.DespawnObstacle(this);
        }
    }
    public enum ObstacleType
    {
        Ground,
        Flying,
        //Monster
    }
}
