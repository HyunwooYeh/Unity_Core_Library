using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GoodsUI : MonoBehaviour
{
    public TextMeshProUGUI goldAmountTxt;
    public TextMeshProUGUI gemAmountTxt;

    public void SetValues()
    {
        var userGoodsData = UserDataManager.instance.GetUserData<UserGoodsData>();
        if (userGoodsData == null)
        {
            Logger.LogError("UserData not found");
        }
        else
        {
            goldAmountTxt.text = userGoodsData.Gold.ToString("N0");
            gemAmountTxt.text = userGoodsData.Gem.ToString("N0");
        }
    }
}
