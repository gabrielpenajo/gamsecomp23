using System;
using System.Collections.Generic;
using UnityEngine;
using static RecipeController;

public class ItemInfo
{

    public Items item;
    public String name;
    public String filePath;
    public String spriteName;
    public Color color;

    public ItemInfo(Items item, String name, String filePath, String spriteName, Color color)
    {
        this.item = item;
        this.name = name;
        this.filePath = filePath;
        this.spriteName = spriteName;
        this.color = color;
    }

    public static ItemInfo GetItemInfo(Items item)
    {
        Dictionary<Items, ItemInfo> itemInfoDict = new Dictionary<Items, ItemInfo>();
        itemInfoDict.Add(Items.Mushroom,new ItemInfo(Items.Mushroom, "Mushroom", "Sprites/mushroom", "mushroom_0", Color.white));
        itemInfoDict.Add(Items.MushroomCozido, new ItemInfo(Items.MushroomCozido, "Mushroom Cozido", "Sprites/mushroom", "mushroom_0", Color.red));
        itemInfoDict.Add(Items.MushroomQueimado, new ItemInfo(Items.MushroomQueimado, "Mushroom Queimado", "Sprites/mushroom", "mushroom_0", Color.black));
        itemInfoDict.Add(Items.Potion1, new ItemInfo(Items.Potion1, "Potion 1", "Sprites/potion", "potion_0", Color.white));
        itemInfoDict.Add(Items.Potion2, new ItemInfo(Items.Potion2, "Potion 2", "Sprites/potion", "potion_2", Color.white));
        itemInfoDict.Add(Items.Potion3, new ItemInfo(Items.Potion3, "Potion 3", "Sprites/potion", "potion_3", Color.white));
        //TODO continuar settando os assets
        return itemInfoDict[item];
    }
}