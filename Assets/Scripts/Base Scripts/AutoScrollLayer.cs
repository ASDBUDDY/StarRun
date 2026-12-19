using UnityEngine;

public class AutoScrollLayer : MonoBehaviour
{
  
    public float scrollSpeed = 0.02f;
    public Vector2 scrollDirection = Vector2.right;
    public GameConstants.SortingLayers.SortLayer SortingLayer;

    private Renderer meshRenderer;
    private Vector2 currentOffset;



    void Start()
    {
        meshRenderer = GetComponent<Renderer>();
        meshRenderer.sortingLayerName = SortingLayer switch
        {
            GameConstants.SortingLayers.SortLayer.BACKGROUND => GameConstants.SortingLayers.BACKGROUND_LAYER,
            GameConstants.SortingLayers.SortLayer.GAMEPLAY => GameConstants.SortingLayers.GAMEPLAY_LAYER,
            GameConstants.SortingLayers.SortLayer.FOREGROUND => GameConstants.SortingLayers.FOREGROUND_LAYER,
            _ => GameConstants.SortingLayers.DEFAULT_LAYER
        };
    }

    void Update()
    {
       
        if (GameplayManager.Instance.CurrentState != GameplayManager.GameState.Gameplay)
            return;

      
        currentOffset += scrollDirection.normalized * (scrollSpeed * Time.deltaTime);
        currentOffset.x = Mathf.Repeat(currentOffset.x, 1f);
        currentOffset.y = Mathf.Repeat(currentOffset.y, 1f);

        
        meshRenderer.material.SetTextureOffset("_BaseMap", currentOffset);
    }
}