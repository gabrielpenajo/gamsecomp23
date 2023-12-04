using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Cinemachine.DocumentationSortingAttribute;

public class Menu : MonoBehaviour
{
    [SerializeField] private AudioSource clickSoundEffect;
    
    public void OnPlayButton()
    {
        clickSoundEffect.Play();
        SceneManager.LoadScene("Dev 3");
    }

    public void OnNewPlayButton()
    {
        clickSoundEffect.Play();
        PlayerPrefs.SetInt("Level", 0);
        SceneManager.LoadScene("Dev 3");
    }

    public void OnMenuButton()
    {
        clickSoundEffect.Play();
        SceneManager.LoadScene("MainMenu");
    }

    public void OnMenuButtonNext()
    {
        clickSoundEffect.Play();
        int level = PlayerPrefs.GetInt("Level");
        PlayerPrefs.SetInt("Level", level + 1);
        SceneManager.LoadScene("MainMenu");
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
