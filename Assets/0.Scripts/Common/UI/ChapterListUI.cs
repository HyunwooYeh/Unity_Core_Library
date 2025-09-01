using System.Collections;
using System.Collections.Generic;
using Gpm.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ChapterListUI : BaseUI
{
    public InfiniteScroll chapterScrollList;
    public GameObject selectedChapterName;
    public TextMeshProUGUI selectedChapterNameTxt;
    public Button selectBtn;

    private int _selectedChapter;

    public override void SetInfo(BaseUIData uiData)
    {
        base.SetInfo(uiData);

        var userPlayData = UserDataManager.instance.GetUserData<UserPlayData>();
        if(userPlayData == null)
            return;
        
        _selectedChapter = userPlayData.SelectedChapter;

        SetSelectedChapter();
        SetChapterScrollList();

        chapterScrollList.MoveTo(_selectedChapter - 1, InfiniteScroll.MoveToType.MOVE_TO_CENTER);
        chapterScrollList.OnSnap = (currentSnappedIndex) =>
        {
            var chapterListUI = UIManager.instance.GetActiveUI<ChapterListUI>() as ChapterListUI;
            if (chapterListUI)
                chapterListUI.OnSnap(currentSnappedIndex + 1);
        };
    }

    private void SetSelectedChapter()
    {
        if(_selectedChapter <= GlobalDefine.MAX_CHAPTER)
        {
            selectedChapterName.SetActive(true);
            selectBtn.gameObject.SetActive(true);

            var itemData = DataTableManager.instance.GetChapterData(_selectedChapter);
            if(itemData != null)
                selectedChapterNameTxt.text = itemData.ChapterName;
        }
        else
        {
            selectedChapterName.SetActive(false);
            selectBtn.gameObject.SetActive(false);
        }
    }

    private void SetChapterScrollList()
    {
        chapterScrollList.Clear();

        for (int i = 1; i <= GlobalDefine.MAX_CHAPTER+1; i++)
        {
            var chapterItemData = new ChapterScrollItemData();
            chapterItemData.ChapterNo = i;
            chapterScrollList.InsertData(chapterItemData);
        }
    }

    public void OnSnap(int selectedChapter)
    {
        _selectedChapter = selectedChapter;
        SetSelectedChapter();
    }

    public void OnClickSelect()
    {
        var userPlayData = UserDataManager.instance.GetUserData<UserPlayData>();
        if(userPlayData == null)
        {
            Logger.LogError("UserPlayData does not exist.");
            return;
        }

        if(_selectedChapter <= userPlayData.MaxClearedChapter + 1)
        {
            userPlayData.SelectedChapter = _selectedChapter;
            LobbyManager.instance.lobbyUIController.SetCurrChapter();
            CloseUI();
        }
    }
}
