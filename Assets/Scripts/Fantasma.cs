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
    GameObject item;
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
            if (item != null)
            {
                Pegavel pItem = item.GetComponent<Pegavel>();
                lista = GameObject.FindGameObjectsWithTag("DOer").ToList().
                    Where(x => x.GetComponent<DOer>().CanDo(pItem)).ToList();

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

        } else
        {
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
                if (item != null)
                {
                    item.transform.parent = null;
                    item.GetComponent<Pegavel>().UnDo();
                    item.GetComponent<Pegavel>().Search();
                    item = null;
                } else
                {
                    alvo.transform.parent = gameObject.transform;
                    alvo.transform.localPosition = Vector3.zero;
                    item = alvo;
                    item.GetComponent<Pegavel>().UnDo();
                    alvo = null;

                }
                Decide();
                return;
            }
            else
            {
                direction = direction.normalized;
            }
            gameObject.transform.position += (Vector3)direction * speed * Time.deltaTime;

        } else
        {
            Decide();
        }
    }
}
