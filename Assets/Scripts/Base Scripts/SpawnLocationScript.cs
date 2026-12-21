using UnityEngine;

public class SpawnLocationScript : MonoBehaviour
{
    public bool IsAvailable =true;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == GameConstants.Layers.OBSTACLE_LAYER || collision.gameObject.layer == GameConstants.Layers.GROUND_LAYER)
        {
            IsAvailable = false;
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == GameConstants.Layers.OBSTACLE_LAYER || collision.gameObject.layer == GameConstants.Layers.GROUND_LAYER)
        {
            IsAvailable = true;
        }
    }
}
