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
        None,
        Plate,
        Bottle,
        Mushroom,
        MushroomCozido,
        MushroomQueimado,
        Potion1,
        Potion2,
        Potion3,
        Potion4
    }

    public enum ItemState
    {
        Cru,
        Cozido,
        Queimado
    }

    IDictionary<Doers, Func<List<Items>, List<Items>>> transitionTable =
        new Dictionary<Doers, Func<List<Items>, List<Items>>>();

    RecipeController()
    {
        transitionTable.Add(Doers.Workbench, HandleWorkbenchRecipe);
        transitionTable.Add(Doers.Stove, HandleStoveRecipe);
    }

    private List<Items> HandleStoveRecipe(List<Items> list)
    {
        if (list.Count == 1)
        {
            switch (list[0])
            {
                case Items.Mushroom:
                    return new List<Items> { Items.MushroomCozido };
                case Items.MushroomCozido:
                    return new List<Items> { Items.MushroomQueimado };
                case Items.Potion2:
                    return new List<Items> { Items.Potion3 };
                case Items.Potion3:
                    return new List<Items>();
                default:
                    return list;
            }

        } else if (list.Count == 2)
        {
            if (list.Contains(Items.Mushroom) && list.Contains(Items.Potion1))
            {
                return new List<Items> { Items.Potion2 };
            }
        }
        return null;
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
        return itemType;
    }

    List<Items> HandleWorkbenchRecipe(List<Items> itemType)
    {
        return itemType;
    }
}
