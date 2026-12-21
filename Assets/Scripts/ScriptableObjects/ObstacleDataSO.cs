using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects / ObstacleDataSO")]
public class ObstacleDataSO : ScriptableObject
{
    public List<ObstacleData> ObstacleDataList;

    public ObstacleData GetObstacleData(ObstacleBaseClass.ObstacleType obstacleType)
    {
        foreach(ObstacleData obstacle in ObstacleDataList)
        {
            if(obstacle.Type == obstacleType)
                return obstacle;

        }

        return ObstacleDataList[0];
    }
}

[System.Serializable]
public class ObstacleData
{
    public string ObstacleName;

    public ObstacleBaseClass.ObstacleType Type;
    public GameObject ObstaclePrefab;
    public int Probability;
    public int PointsWorth;
    public bool IsBounceable;

    public Vector2 SpawnHeight;

};
