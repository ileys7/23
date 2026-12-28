using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ATMControlUI_ReturnObject : ATMControlUIPage
{
    public AudioClip receiveCard;
    public AudioClip receivePassbook;

    public override void Enter()
    {
        if (FinancialManagement_Training.GetInstance().transactionType == FinancialManagement_Training.TransactionType.Card)
            AudioSource.PlayClipAtPoint(receiveCard, ParentUI.transform.position);
        else
            AudioSource.PlayClipAtPoint(receivePassbook, ParentUI.transform.position);
    }
}
