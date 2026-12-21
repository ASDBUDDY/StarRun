using UnityEngine;

public class MonsterObstacleScript : ObstacleBaseClass
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected  new void Start()
    {
        Type = ObstacleType.Monster;
        base.Start();
    }

    
}
