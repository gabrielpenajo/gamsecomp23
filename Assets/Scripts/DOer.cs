using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DOer : MonoBehaviour
{
    // Start is called before the first frame update
    GameObject current;
    [SerializeField] GameObject spawn;
    [SerializeField] RecipeController.Doers doerType;
    public bool Do(GameObject pegavel)
    {
        if (current == null)
        {
            current = pegavel;
            MovePegavelToDoer();
            return true;
        }
        else
        {
            return false;
        }
    }

    void MovePegavelToDoer()
    {
        current.transform.parent = spawn.transform;
        current.transform.position = spawn.transform.position;
        current.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        current.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        current.GetComponent<Rigidbody2D>().angularVelocity = 0;
        current.GetComponent<Rigidbody2D>().freezeRotation = true;
    }

    public void ReleasePegavel()
    {
        current = null;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
