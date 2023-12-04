using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [SerializeField] private AudioSource clickSoundEffect;
    
    public void OnPlayButton()
    {
        clickSoundEffect.Play();
        SceneManager.LoadScene(1);
    }

    public void OnQuitButton()
    {
        clickSoundEffect.Play();
        Application.Quit();
    }
    
    public void OnNextButton()
    {
        clickSoundEffect.Play();
        //TODO
    }
}
