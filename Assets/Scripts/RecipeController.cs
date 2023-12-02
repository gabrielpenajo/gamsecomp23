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
        MushroomCozido,
        MushroomQueimado,
        Potion1,
        Potion2,
        Potion3,
        Potion4
    }

    IDictionary<Doers, Func<List<Items>, List<Items>>> transitionTable =
        new Dictionary<Doers, Func<List<Items>, List<Items>>>();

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

    public List<Items> CraftFromDoer(Doers doerType, List<Items> itemType)
    {
        if (transitionTable.ContainsKey(doerType))
        {
            var craftedItem = transitionTable[doerType](itemType);
            return craftedItem;
        }
        return new List<Items>();
    }

    List<Items> HandleWorkbenchRecipe(List<Items> itemType)
    {
        return itemType;
    }
}
