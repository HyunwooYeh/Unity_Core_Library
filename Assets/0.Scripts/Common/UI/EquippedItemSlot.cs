using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class EquippedItemSlot : MonoBehaviour
{
    public Image addIcon;
    public Image equippedItemGradeBg;
    public Image equippedItemIcon;
    
    private UserItemData _equippedItemData;

    public void SetItem(UserItemData userItemData)
    {
        _equippedItemData = userItemData;
        
        addIcon.gameObject.SetActive(false);
        equippedItemIcon.gameObject.SetActive(true);
        equippedItemGradeBg.gameObject.SetActive(true);
        
        ItemGrade itemgrade = (ItemGrade)(_equippedItemData.itemId / 1000 % 10);
        var gradeBgTexture = TextureCache.Load($"Textures/{itemgrade}");
        
        if(gradeBgTexture)
            equippedItemGradeBg.sprite = Sprite.Create(gradeBgTexture, new Rect(0, 0, gradeBgTexture.width, gradeBgTexture.height), new Vector2(1f, 1f));
        
        var sb = new StringBuilder(_equippedItemData.itemId.ToString());
        sb[1] = '1';
        var itemIconName = sb.ToString();

        var itemIconTexture = TextureCache.Load($"Textures/{itemIconName}");
        if(itemIconTexture)
        {
            equippedItemIcon.sprite = Sprite.Create(itemIconTexture, new Rect(0, 0, itemIconTexture.width, itemIconTexture.height), new Vector2(1f, 1f));
        }
    }
    
    public void ClearItem()
    {
        _equippedItemData = null;

        addIcon.gameObject.SetActive(true);
        equippedItemIcon.gameObject.SetActive(false);
        equippedItemGradeBg.gameObject.SetActive(false);
    }

    public void OnClickEquippedItemSlot()
    {
        var uiData = new EquipmentUIData();
        uiData.SerialNumber = _equippedItemData.serialNumber;
        uiData.ItemId = _equippedItemData.itemId;
        uiData.IsEquipped = true;
        UIManager.instance.OpenUI<EquipmentUI>(uiData);
    }
}
