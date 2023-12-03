using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static RecipeController;

public class PedidosController : MonoBehaviour
{
    public static Gerente gerente;
    public static PedidosController rController = null;

    public static List<Pedido> pedidos = new List<Pedido>();
    PedidosController()
    {

    }

    public void AdicionaPedido(Cliente cliente, double tempo, Items pedido)
    {
        pedidos.Add(new Pedido(pedido, cliente, tempo));
        pedidos.Sort((x, y) => x.tempoEsperando.CompareTo(y.tempoEsperando));
        gerente.Atualiza();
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
                pedidos.RemoveAt(i);
            }
            gerente.Atualiza();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject item = collision.gameObject;
        if (item.tag == "pegavel")
        {
            item.tag = "pedido";
            Pegavel pegavel = item.GetComponent<Pegavel>();

            for (int i = 0; i < pedidos.Count; i++)
            {
                if (pedidos[i].pedido == pegavel.itemType)
                {
                    pedidos[i].cliente.TaPronto(item);
                    pedidos.RemoveAt(i);
                    break;

                }
            }
            gerente.Atualiza();
        }
    }

}
