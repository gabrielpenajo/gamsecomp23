using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static RecipeController;

public class PedidosController : MonoBehaviour
{
    public static Gerente gerente;
    public static PedidosController rController = null;

    public static List<Pedido> pedidos = new List<Pedido>();

    public bool finished = false;

    public int totalPedidos = 0;
    public int pedidosEntregues = 0;
    public int pedidosPerdidos = 0;


    PedidosController()
    {

    }

    public void AdicionaPedido(Cliente cliente, double tempo, Items pedido)
    {
        pedidos.Add(new Pedido(pedido, cliente, tempo));
        pedidos.Sort((x, y) => x.tempoEsperando.CompareTo(y.tempoEsperando));
        gerente.Atualiza();
        totalPedidos += 1;
    }

    void Start()
    {
        if (rController == null)
        {
            rController = this;
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < pedidos.Count; i++)
        {
            pedidos[i].tempoEsperando -= Time.deltaTime;
            if (pedidos[i].tempoEsperando <= 0)
            {
                pedidos[i].cliente.Expirou();
                pedidosPerdidos += 1;
                pedidos.RemoveAt(i);
            }
            gerente.Atualiza();
        }
        if (totalPedidos <= pedidosEntregues + pedidosPerdidos && totalPedidos!=0 && finished)
        {
            Debug.Log("haushduahsduhasudh");
            AcabouOJogo();
        }
    }

    void AcabouOJogo()
    {
        Debug.Log("Acabou o jogo");
        PlayerPrefs.SetFloat("Nota", (5f*pedidosEntregues/totalPedidos));
        StaticData.pontuacao = (5f * pedidosEntregues / totalPedidos);
        pedidosEntregues = 0;
        totalPedidos = 0;
        pedidosPerdidos = 0;
        finished = false;
        SceneManager.LoadScene("Findi");
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject item = collision.gameObject;
        if (item.tag == "pegavel")
        {
            Pegavel pegavel = item.GetComponent<Pegavel>();

            for (int i = 0; i < pedidos.Count; i++)
            {
                if (pedidos[i].pedido == pegavel.itemType)
                {
                    item.transform.parent = null;
                    item.tag = "pedido";
                    pedidos[i].cliente.TaPronto(item);
                    pedidosEntregues += 1;
                    pedidos.RemoveAt(i);
                    break;

                }
            }
            gerente.Atualiza();
        }
    }

}
