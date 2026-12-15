using UnityEngine;

public class BulletObstacleScript : ObstacleBaseClass
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected  new void Start()
    {
        Type = ObstacleType.Flying;
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
