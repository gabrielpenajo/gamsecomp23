using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Fantasma : MonoBehaviour
{
    // Start is called before the first frame update

    float descanso = 0;
    Vector2 direction = Vector2.zero;
    GameObject alvo;
    [SerializeField] float speed = 1f;
    [SerializeField] float tempoDescanso = 3f;

    void Start()
    {
        Decide();
    }

    void Decide()
    {
        float random = Random.Range(0, 4);
        if (random <= 2)
        {
            random = Random.Range(0, 4);
            List<GameObject> lista;
            if (random < 1)
            {
                lista = GameObject.FindGameObjectsWithTag("DOer").ToList();

            } else if (random < 2)
            {
                lista = GameObject.FindGameObjectsWithTag("Player").ToList();
            } else
            {
                lista = GameObject.FindGameObjectsWithTag("pegavel").ToList();
            }

            if (lista.Count > 0)
            {
                alvo = lista[Random.Range(0, lista.Count)];

            } else
            {
                alvo = null;
                descanso = tempoDescanso;
                direction = Vector2.zero;
            }
        }
        else
        {
            alvo = null;
            descanso = tempoDescanso;
            direction = Vector2.zero;
        }
        if (alvo != null)
        {
        direction = (alvo.transform.position - transform.position);
        Debug.Log("Decided " + alvo.name + " "+ System.Math.Abs(direction.magnitude));

        } else
        {
            Debug.Log("Decided null");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (descanso > 0)
        {
            descanso -= Time.deltaTime;
            return;
        } else if (alvo == null)
        {
            Decide();

        }
        if (alvo != null)
        {
            direction = (alvo.transform.position - transform.position);
            if (System.Math.Abs(direction.magnitude) < 0.2f)
            {
                Decide();
                return;
            }
            else
            {
                direction = direction.normalized;
            }
            Debug.Log(direction);
            gameObject.transform.position += (Vector3)direction * speed * Time.deltaTime;

        } else
        {
            Decide();
        }
    }
}
