using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecipeController : MonoBehaviour
{

    public static RecipeController rController = null;

    public enum Doers
    {
        Stove,
        Workbench,
        Oven
    }

    public enum Items
    {
        Mushroom,
        Potion1,
        Potion2,
        Potion3,
        Potion4
    }

    IDictionary<Doers, Func<Items, Items>> transitionTable = new Dictionary<Doers, Func<Items, Items>>();

    RecipeController()
    {
        transitionTable.Add(Doers.Workbench, HandleWorkbenchRecipe);
    }

    // Start is called before the first frame update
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
        
    }

    public Items CraftFromDoer(Doers doerType, Items itemType)
    {
        if (transitionTable.ContainsKey(doerType))
        {
            var craftedItem = transitionTable[doerType](itemType);
            Debug.Log(craftedItem);
            return craftedItem;
        }
        return 0;
    }

    Items HandleWorkbenchRecipe(Items itemType)
    {
        return itemType;
    }
}
