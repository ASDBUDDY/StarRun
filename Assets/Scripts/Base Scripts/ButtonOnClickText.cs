using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ButtonOnClickText : MonoBehaviour
{
    public TextMeshProUGUI ButtonText;
    public float Ypos;
   


    public void PointerDown()
    {
        ButtonText.alpha = 0.5f;
        ButtonText.rectTransform.localPosition = new Vector3(ButtonText.rectTransform.localPosition.x, ButtonText.rectTransform.localPosition.y - Ypos, 0);
    }

    public void PointerUp()
    {
        ButtonText.alpha = 1.0f;
        ButtonText.rectTransform.localPosition = new Vector3(ButtonText.rectTransform.localPosition.x, ButtonText.rectTransform.localPosition.y + Ypos, 0);
    }
  
}
