using System.Collections;
using System.Collections.Generic;
using Gpm.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ChapterScrollItemData : InfiniteScrollData
{
    public int ChapterNo;
}

public class ChapterScrollItem : InfiniteScrollItem
{
    public GameObject currChapter;
    public RawImage currChapterBg;
    public Image dim;
    public Image lockIcon;
    public Image round;
    public ParticleSystem comingSoonFX;
    public TextMeshProUGUI comingSoonTxt;

    private ChapterScrollItemData _chapterScrollItemData;

    public override void UpdateData(InfiniteScrollData scrollData)
    {
        base.UpdateData(scrollData);

        _chapterScrollItemData = scrollData as ChapterScrollItemData;
        if(_chapterScrollItemData == null)
        {
            Logger.LogError("Invalid ChapterScrollItemData.");
            return;
        }

        if(_chapterScrollItemData.ChapterNo > GlobalDefine.MAX_CHAPTER)
        {
            currChapter.SetActive(false);
            comingSoonFX.gameObject.SetActive(true);
            comingSoonTxt.gameObject.SetActive(true);
        }
        else
        {
            currChapter.SetActive(true);
            comingSoonFX.gameObject.SetActive(false);
            comingSoonTxt.gameObject.SetActive(false);

            var userPlayData = UserDataManager.instance.GetUserData<UserPlayData>();
            if(userPlayData != null)
            {
                var isLocked = _chapterScrollItemData.ChapterNo > userPlayData.MaxClearedChapter + 1;
                dim.gameObject.SetActive(isLocked);
                lockIcon.gameObject.SetActive(isLocked);
                round.color = isLocked ? new Color(0.5f, 0.5f, 0.5f, 1f) : Color.white;
            }

            var bgTexture = TextureCache.Load($"ChapterBG/Background_{_chapterScrollItemData.ChapterNo:D3}");
            if (bgTexture)
                currChapterBg.texture = bgTexture;
            
        }
    }
}
