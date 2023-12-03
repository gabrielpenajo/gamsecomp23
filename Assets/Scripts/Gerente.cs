using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static System.Net.Mime.MediaTypeNames;

public class Gerente : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] TextMeshProUGUI Text1;
    [SerializeField] TextMeshProUGUI Text2;
    [SerializeField] TextMeshProUGUI Text3;
    [SerializeField] TextMeshProUGUI Text4;


    [SerializeField] SpriteLoader SpriteLoader1;
    [SerializeField] SpriteLoader SpriteLoader2;
    [SerializeField] SpriteLoader SpriteLoader3;
    [SerializeField] SpriteLoader SpriteLoader4;

    private List<TextMeshProUGUI> Textos;
    private List<SpriteLoader> Sprites;


    void Start()
    {
        PedidosController.gerente = this;
        Textos = new List<TextMeshProUGUI> { Text1, Text2, Text3, Text4};
        Sprites = new List<SpriteLoader> { SpriteLoader1, SpriteLoader2, SpriteLoader3, SpriteLoader4 };
    }

    public void Atualiza()
    {
        for (int i = 0; i <  4; i++)
        {
            if (i >= PedidosController.pedidos.Count)
            {
                Textos[i].text = "";
                Sprites[i].gameObject.SetActive(false);
            } else
            {
                Debug.Log(PedidosController.pedidos.Count);
                Textos[i].text = (PedidosController.pedidos[i].tempoEsperando.ToString(".") + " s");
                Sprites[i].item = PedidosController.pedidos[i].pedido;
                Sprites[i].LoadImage();
                Sprites[i].gameObject.SetActive(true);
            }
        }
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
