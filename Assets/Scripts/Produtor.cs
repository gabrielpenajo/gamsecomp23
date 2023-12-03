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
    Collider2D boxCollider;


    void Start()
    {
        boxCollider = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Produzir();
    }

    void Produzir()
    {

        if (current != null && !transform.position.Equals(current.transform.position))
        {
            current = null;
        }

        if (current == null)
        {
            current = Instantiate(prefab);
            current.GetComponent<Pegavel>().itemType = tipo;
            current.transform.position = 1 * transform.position;
            current.GetComponent<SpriteLoader>().LoadSprite();
        }
    }

}
