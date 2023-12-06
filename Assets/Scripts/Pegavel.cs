using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static RecipeController;

public class Pegavel : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] BoxCollider2D boxCollider2D;
    DOer currentDOer;
    [SerializeField] public Items itemType;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setItemType(RecipeController.Items _itemType)
    {
        itemType = _itemType;
    }

    public RecipeController.Items getItemType()
    {
        return itemType;
    }

    public void UnDo()
    {
        if (currentDOer != null)
        {
            currentDOer.ReleasePegavel();
            currentDOer = null;
        }
    }

    public void OnMouseUp()
    {
        
    }

    public void Search()
    {
        // Check for objects in the box collider

        List<GameObject> Doers = GameObject.FindGameObjectsWithTag("DOer").ToList();
        Doers.Sort((x, y) => Vector2.Distance(x.transform.position, this.transform.position).CompareTo(Vector2.Distance(y.transform.position, this.transform.position)));
        for (int i = 0; i < Doers.Count; i++)
        {
            if (VerifyCollision(Doers[i].GetComponent<BoxCollider2D>(), boxCollider2D))
            { DOer doer = Doers[i].GetComponent<DOer>();
                if (doer.Do(this))
                {
                    UnDo();
                    currentDOer = doer;
                    break;
                }
            } 
        }
    }
    bool VerifyCollision(Collider2D collider1, Collider2D collider2)
    {
        return collider1.bounds.Intersects(collider2.bounds);
    }

    public void LoadSprite()
    {
        SpriteLoader loader = gameObject.GetComponent<SpriteLoader>();
        loader.LoadSprite();
    }
}
