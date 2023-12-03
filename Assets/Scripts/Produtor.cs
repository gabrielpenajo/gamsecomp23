using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static RecipeController;

public class Produtor : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] GameObject prefab;
    [SerializeField] Items tipo;
    [SerializeField] float taxaDeProdução;

    float timer = 0;
    GameObject current;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > taxaDeProdução)
        {
            timer = 0;
            Produzir();
        }
    }

    void Produzir()
    {

        if (current != null)
        {
            Debug.Log((current.transform.position - transform.position).magnitude);
            if ((current.transform.position - gameObject.transform.position).magnitude > 1)
            {
                current = null;
            }
        }


        if (current == null)
        {
            current = Instantiate(prefab, transform);
            current.GetComponent<Pegavel>().itemType = tipo;
            current.transform.position = transform.position;
        }
    }
}
