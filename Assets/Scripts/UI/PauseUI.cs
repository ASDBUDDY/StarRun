using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{


   
    public Animator PauseAnimator;
    public Button Resume;
    public bool LoadingScene = false;


    public string EndAnim;


    private void Awake()
    {
        PauseAnimator =GetComponent<Animator>();
    }
    private void OnEnable()
    {
      
        Resume.Select();
    }





    public void ToggleUI(bool flag =true)
    {

       
        
            PauseAnimator.Play(EndAnim);
            
        
    }

 

    public void OnQuit()
    {
        if (LoadingScene)
            return;

        SceneManager.LoadScene(0);

        LoadingScene = true;
    }

    public void UnPauseGame()
    {
        TimeManager.Instance.PauseGame(false);
        Debug.Log("unpause");
    }

}
