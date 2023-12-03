using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static RecipeController;

public class Cliente : MonoBehaviour
{
    // Start is called before the first frame update
    enum State
    {
        IndoAli,
        Esperando,
        Pegando,
        Centralizando,
        IndoEmbora,
        Morrendo,
        Morto
    }

    State state;
    [SerializeField] float speed;
    [SerializeField] public float timeToWait;
    [SerializeField] public float timeToDie;
    [SerializeField] public GameObject center;
    [SerializeField] public GameObject spawn;
    [SerializeField] GameObject fantasma;
    [SerializeField] float pegandoRange;
    public GameObject pedidoObj;
    float waitTimeElapsed = 0;
    float dieTimeElapsed = 0;
    public Items pedido;
    private Rigidbody2D rb;

    void Start()
    {
        state = State.IndoAli;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(state);
        switch (state)
        {
          
            case State.IndoAli:
                rb.mass = 1f;
                transform.position = Vector3.MoveTowards(transform.position, center.transform.position, speed * Time.deltaTime);
                if ((transform.position - center.transform.position).magnitude < 0.1f)
                {
                    Pedir();
                    state = State.Esperando;
                }
                break;
            case State.Esperando:
                rb.mass = 0.01f;

                break;
            case State.Pegando:
                transform.position = Vector3.MoveTowards(transform.position, pedidoObj.transform.position, speed * Time.deltaTime);
                if ((transform.position - pedidoObj.transform.position).magnitude < pegandoRange)
                {
                    Pegar();
                    state = State.Centralizando;
                }
                break;
            case State.Centralizando:
                transform.position = Vector3.MoveTowards(transform.position, center.transform.position, speed * Time.deltaTime);
                if ((transform.position - center.transform.position).magnitude < 0.1f)
                {
                    state = State.IndoEmbora;
                }
                break;
            case State.IndoEmbora:
                transform.position = Vector3.MoveTowards(transform.position, spawn.transform.position, speed * Time.deltaTime);
                if ((transform.position - spawn.transform.position).magnitude < 0.1f)
                {
                    gameObject.SetActive(false);
                }
                break;
            case State.Morrendo:
                dieTimeElapsed += Time.deltaTime;
                if (dieTimeElapsed >= timeToDie)
                {
                    state = State.Morto;
                }
                break;
            case State.Morto:
                gameObject.SetActive(false);
                Instantiate(fantasma, transform.position, Quaternion.identity);
                break;
        }
    }

    private void Pegar()
    {
        pedidoObj.SetActive(false);
    }

    private void Pedir()
    {
        PedidosController.rController.AdicionaPedido(this, timeToWait, pedido);
    }

    public void TaPronto(GameObject obj)
    {
        if (state != State.Morto)
        {
            rb.isKinematic = true;

            state = State.Pegando;
            pedidoObj = obj;
        }
    }

    public void Expirou()
    {
        if (state != State.Morto)
        {
            state = State.Morrendo;
        }
    }
}
