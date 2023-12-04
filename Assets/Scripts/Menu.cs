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
        SceneManager.LoadScene("Dev 3");
    }

    public void OnQuitButton()
    {
        clickSoundEffect.Play();
        Application.Quit();
    }
    
    public void OnNextButton()
    {
        clickSoundEffect.Play();
        int level = PlayerPrefs.GetInt("Level");
        PlayerPrefs.SetInt("Level", level + 1);

        // TODO: Mudar para 4 quando tiver mais fases
        if (level < 4) 
            SceneManager.LoadScene("Dev 3");
        else
            SceneManager.LoadScene("Obrigado");
    }

    public void OnRedoButton()
    {
        clickSoundEffect.Play();
        SceneManager.LoadScene("Dev 3");
    }
}
