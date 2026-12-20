using Unity.VisualScripting;
using UnityEngine;

public class LedgeObstacleScript : ObstacleBaseClass
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected  new void Start()
    {
        Type = ObstacleType.Ledge;
        base.Start();
    }

   
    
  

    
}
