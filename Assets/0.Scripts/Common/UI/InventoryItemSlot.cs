using System.Text;
using Gpm.Ui;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItemSlotData : InfiniteScrollData
{
    public long SerialNumber;
    public int ItemId;
}
public class InventoryItemSlot : InfiniteScrollItem
{
    public Image itemGradeBg;
    public Image itemIcon;
    private InventoryItemSlotData _inventoryItemSlotData;
    public override void UpdateData(InfiniteScrollData scrollData)
    {
        base.UpdateData(scrollData);
        _inventoryItemSlotData = scrollData as InventoryItemSlotData;
        if (_inventoryItemSlotData == null)
        {
            Logger.LogError("InventoryItemSlot Data is null");
            return;
        }

        var itemgrade = (ItemGrade)((_inventoryItemSlotData.ItemId / 1000) % 10);
        var gradeBgTexture = TextureCache.Load($"Textures/{itemgrade}");
        if (gradeBgTexture)
        {
            itemGradeBg.sprite = Sprite.Create(gradeBgTexture,
                new Rect(0, 0, gradeBgTexture.width, gradeBgTexture.height), new Vector2(1f, 1f));
        }
        StringBuilder sb = new StringBuilder(_inventoryItemSlotData.ItemId.ToString());
        sb[1] = '1';
        var itemIconName = sb.ToString();
        var itemIconTexture = TextureCache.Load($"Textures/{itemIconName}");
        if (itemIconTexture)
        {
            itemIcon.sprite = Sprite.Create(itemIconTexture,
                new Rect(0, 0, itemIconTexture.width, itemIconTexture.height), new Vector2(1f, 1f));
        }
    }
    public void OnClickInventoryItemSlot()
    {
        var uiData = new EquipmentUIData();
        uiData.SerialNumber = _inventoryItemSlotData.SerialNumber;
        uiData.ItemId = _inventoryItemSlotData.ItemId;
        UIManager.instance.OpenUI<EquipmentUI>(uiData);
    }
}
