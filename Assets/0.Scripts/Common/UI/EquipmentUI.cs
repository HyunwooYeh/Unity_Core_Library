using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class EquipmentUIData : BaseUIData
{
    public long SerialNumber;
    public int ItemId;
    public bool IsEquipped;
}
public class EquipmentUI : BaseUI
{
    public Image itemGradeBg;
    public Image itemIcon;
    public TextMeshProUGUI itemGradeTxt;
    public TextMeshProUGUI itemNameTxt;
    public TextMeshProUGUI attackPowerAmountTxt;
    public TextMeshProUGUI defenseAmountTxt;
    public TextMeshProUGUI equipBtnTxt;
    
    private EquipmentUIData _equipmentUIData;

    public override void SetInfo(BaseUIData uiData)
    {
        base.SetInfo(uiData);
        _equipmentUIData = uiData as EquipmentUIData;
        if (_equipmentUIData == null)
        {
            Logger.LogError("EquipmentUIData is null");
            return;
        }
        var itemData = DataTableManager.instance.GetItemData(_equipmentUIData.ItemId);
        if (itemData == null)
        {
            Logger.LogError("EquipmentUIData is null");
            return;
        }
        
        var itemGrade = (ItemGrade)(_equipmentUIData.ItemId / 1000 % 10);
        var gradeBgTexture = TextureCache.Load($"Textures/{itemGrade}");
        if (gradeBgTexture)
        {
            itemGradeBg.sprite = Sprite.Create(gradeBgTexture, new Rect(0, 0, gradeBgTexture.width, gradeBgTexture.height), new Vector2(1f, 1f));
        }
        itemGradeTxt.text = itemGrade.ToString();
        var hexColor = string.Empty;
        switch (itemGrade)
        {
            case ItemGrade.Common:
                hexColor = "#1AB3FF";
                break;
            case ItemGrade.Uncommon:
                hexColor = "#51C52C";
                break;
            case ItemGrade.Rare:
                hexColor = "#EA5AFF";
                break;
            case ItemGrade.Epic:
                hexColor = "#FF9900";
                break;
            case ItemGrade.Legendary:
                hexColor = "#F24949";
                break;
            default:
                break;
        }

        if (ColorUtility.TryParseHtmlString(hexColor, out var color))
            itemGradeTxt.color = color;
        
        StringBuilder sb = new StringBuilder(_equipmentUIData.ItemId.ToString());
        sb[1] = '1';
        var itemIconName = sb.ToString();

        var itemIconTexture = TextureCache.Load($"Textures/{itemIconName}");
        if (itemIconTexture)
            itemIcon.sprite = Sprite.Create(itemIconTexture, new Rect(0, 0, itemIconTexture.width, itemIconTexture.height), new Vector2(1f, 1f));
        

        itemNameTxt.text = itemData.ItemName;
        attackPowerAmountTxt.text = $"+{itemData.AttackPower}";
        defenseAmountTxt.text = $"+{itemData.Defense}";
        equipBtnTxt.text = _equipmentUIData.IsEquipped ? "Unequip" : "Equip";
    }

    public void OnClickEquipBtn()
    {
        var userInventoryData = UserDataManager.instance.GetUserData<UserInventoryData>();
        if(userInventoryData == null)
        {
            Logger.Log("UserInventoryData does not exist.");
            return;
        }

        if(_equipmentUIData.IsEquipped)
            userInventoryData.UnequipItem(_equipmentUIData.SerialNumber, _equipmentUIData.ItemId);
        else
            userInventoryData.EquipItem(_equipmentUIData.SerialNumber, _equipmentUIData.ItemId);
        

        userInventoryData.SaveData();

        var inventoryUI = UIManager.instance.GetActiveUI<InventoryUI>() as InventoryUI;
        if(inventoryUI)
        {
            if(_equipmentUIData.IsEquipped)
                inventoryUI.OnUnequipItem(_equipmentUIData.ItemId);
            
            else
                inventoryUI.OnEquipItem(_equipmentUIData.ItemId);
        }

        CloseUI();
    }
}
