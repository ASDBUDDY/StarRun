using UnityEngine;

public class BounceDetectorScript : MonoBehaviour
{
    private ObstacleBaseClass MainObstacle;

    private void Awake()
    {
        MainObstacle = GetComponentInParent<ObstacleBaseClass>();
    }

   
   public void OnDeath() => MainObstacle.DestroyObstacle();
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.collider.gameObject.layer == GameConstants.Layers.PLAYER_LAYER)
        {
            
            if(MainObstacle)
                MainObstacle.OnBounced(); 
        }
    }
}
