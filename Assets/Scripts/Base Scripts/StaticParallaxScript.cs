using System.Collections.Generic;
using UnityEngine;

public class StaticParallaxScript : MonoBehaviour
{
    public GameObject MainCam;
    public Vector2 ParallaxEffect;
    public bool HorizontalEffect, VerticalEffect;
   

    private Vector2 spriteLength;
  

    // Start is called before the first frame update
    void Start()
    {

        Sprite MainSprite = GetComponent<SpriteRenderer>().sprite;
        Texture2D texture = MainSprite.texture;
        spriteLength = new Vector2(texture.width / MainSprite.pixelsPerUnit, texture.height / MainSprite.pixelsPerUnit);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (GameplayManager.Instance.CurrentState != GameplayManager.GameState.Gameplay)
            return;

        Transform camTransform = MainCam.transform;

        
        transform.position -= new Vector3( TimeManager.Instance.DeltaTime * ParallaxEffect.x, TimeManager.Instance.DeltaTime * ParallaxEffect.y);
       

        if (HorizontalEffect)
            if (Mathf.Abs(camTransform.position.x - transform.position.x) >= spriteLength.x)
            {
                float offsetPosX = (camTransform.position.x - transform.position.x) % spriteLength.x;
                transform.position = new Vector3(camTransform.position.x + offsetPosX, transform.position.y);
            }

        if (VerticalEffect)
            if (Mathf.Abs(camTransform.position.y - transform.position.y) >= spriteLength.y)
            {
                float offsetPosY = (camTransform.position.y - transform.position.y) % spriteLength.y;
                transform.position = new Vector3(transform.position.x, camTransform.position.y + offsetPosY);
            }
    }
}

public class ParallaxBackgrounds
{
    public List<GameObject> BackgroundObjs;

    public float ParallaxSpeed;
}

