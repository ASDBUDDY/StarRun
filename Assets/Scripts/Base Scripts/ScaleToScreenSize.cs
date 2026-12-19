using UnityEngine;

public class ScaleToScreenSize : MonoBehaviour
{
    private Vector2 screenRes;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        screenRes = new Vector2(Screen.width, Screen.height);
        MatchToScreenSize();
    }

    // Update is called once per frame
    void Update()
    {
        if(screenRes.x != Screen.width || screenRes.y != Screen.height)
        {
            MatchToScreenSize ();
            screenRes.x = Screen.width;
            screenRes.y = Screen.height;
        }
    }

    private void MatchToScreenSize()
    {
        /*float planeToCameraDistance = Vector3.Distance(gameObject.transform.position, Camera.main.transform.position);
        float planeHeightScale = (2.0f * Mathf.Tan(0.5f * Camera.main.fieldOfView * Mathf.Deg2Rad) * planeToCameraDistance) / 10.0f;
        float planeWidthScale = planeHeightScale * Camera.main.aspect;
        gameObject.transform.localScale = new Vector3(planeWidthScale, 1, planeHeightScale);*/

        float quadHeight = Camera.main.orthographicSize * 2.0f;
        float quadWidth = quadHeight * Camera.main.aspect;
        transform.localScale = new Vector3(quadWidth, quadHeight, 1);
    }
}
