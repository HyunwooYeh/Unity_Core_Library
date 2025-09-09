using UnityEngine;

public class InGameUIController : MonoBehaviour
{
    public void Init() {}

    public void OnClickUpgrade(int upgradeId)
    {
        if (!UpgradeManager.instance.TryUpgrade(upgradeId))
        {
            Logger.Log("Not enough gold");
        }
    }
}
