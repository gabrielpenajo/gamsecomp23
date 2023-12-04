using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class GetPontuacao : MonoBehaviour
{
    [SerializeField] Text pontuacaoText;
    
    // Start is called before the first frame update
    void Start()
    {
        string pontuacao = PlayerPrefs.GetFloat("Nota").ToString("#.#");
        if (pontuacao == "")
        {
            pontuacao = "0";
        }
        pontuacaoText.text = pontuacao;
    }
}
