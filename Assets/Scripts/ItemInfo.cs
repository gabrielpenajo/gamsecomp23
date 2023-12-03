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
        itemInfoDict.Add(Items.Mushroom,new ItemInfo(Items.Mushroom, "Mushroom", "Sprites/mushroom", "mushroom_24", Color.white));
        itemInfoDict.Add(Items.MushroomCozido, new ItemInfo(Items.MushroomCozido, "Mushroom Cozido", "Sprites/mushroom", "mushroom_3", Color.white));
        itemInfoDict.Add(Items.MushroomQueimado, new ItemInfo(Items.MushroomQueimado, "Mushroom Queimado", "Sprites/mushroom", "mushroom_3", Color.black));
        itemInfoDict.Add(Items.Potion1, new ItemInfo(Items.Potion1, "Potion 1", "Sprites/potion", "potion_29", Color.white));
        itemInfoDict.Add(Items.Potion2, new ItemInfo(Items.Potion2, "Potion 2", "Sprites/potion", "potion_19", Color.white));
        itemInfoDict.Add(Items.MushroomNaoAzul, new ItemInfo(Items.MushroomNaoAzul, "Mushroom Nao Azul", "Sprites/mushroom", "mushroom_20", Color.white));
        itemInfoDict.Add(Items.MushroomAzul, new ItemInfo(Items.MushroomAzul, "Mushroom Azul", "Sprites/mushroom", "mushroom_11", Color.white));
        itemInfoDict.Add(Items.PotionEstragado, new ItemInfo(Items.PotionEstragado, "Potion Estragado", "Sprites/potion", "potion_11", Color.white));
        //TODO continuar settando os assets
        return itemInfoDict[item];
    }
}