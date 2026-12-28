using System.Collections;
using UnityEngine;

public class ATMControlUI : MonoBehaviour
{
    public enum Page
    {
        Start,
        SelectType,
        Password,
        WithdrawalGroup,
        WithdrawalValue,
        WithdrawalCheck,
        IssueReciept,
        ReturnObject,
        End,
        SelectBank,
        AccountNum,
        TransferAmount,
        TransferWarning,
        TransferReciept,
        TransferEndCard,
        TransferEndPassbook
    }

    [SerializeField]
    private ATMControlUIPage[] uiPages;

    private ATMControlUIPage _curPage;

    private void Awake()
    {
        for (int i = 0; i < uiPages.Length; i++)
        {
            uiPages[i].Init(this);
            uiPages[i].Close();
        }
    }

    private void Start()
    {
        ChangePage(ATMControlUI.Page.Start);
    }

    public ATMControlUIPage GetPage(Page page)
    {
        return uiPages[(int)page];
    }

    public void ChangePage(Page page)
    {
        if (_curPage != null)
        {
            _curPage.Exit();
            _curPage.Close();
        }

        //for (int i = 0; i < uiPages.Length; i++)
        //{
        //    if ((Page)i == page)
        //        continue;

        //    uiPages[i].Close();
        //}

        _curPage = uiPages[(int)page];
        _curPage.Open();
        _curPage.Enter();
    }
}
