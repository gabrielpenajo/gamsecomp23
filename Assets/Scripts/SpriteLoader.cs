using System.Collections;
using UnityEngine;

public class SpriteLoader : MonoBehaviour
{
    // Start is called before the first frame update
    Pegavel pegavel;
    SpriteRenderer spriteRenderer;
    ItemInfo itemInfo;
    void Start()
    {
       LoadSprite();
    }

    public void LoadSprite()
    {
        pegavel = gameObject.GetComponent<Pegavel>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        itemInfo = ItemInfo.GetItemInfo(pegavel.itemType);
        Sprite[] loadedSprites = Resources.LoadAll<Sprite>(itemInfo.filePath);
        if (loadedSprites.Length != 0)
        {
            for (int i = 0; i < loadedSprites.Length; i++)
            {
                if (loadedSprites[i].name == itemInfo.spriteName)
                {
                    spriteRenderer.sprite = loadedSprites[i];
                    break;
                }
                else
                {
                    Debug.Log(loadedSprites[i].name);
                }
            }
        }
        spriteRenderer.color = itemInfo.color;
    }

    // Update is called once per frame
    void Update()
    {

    }



}