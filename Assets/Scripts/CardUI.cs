using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
    public int cardIndex; // 해당 카드가 손패 리스트에서 몇 번째인지
    public TurnManager turnManager;

    void Start()
    {
        // 텍스트 UI에 클릭 이벤트 추가
        GetComponent<Button>().onClick.AddListener(OnClickCard);
    }

    void OnClickCard()
    {
        turnManager.PlayCard(cardIndex);
    }
}
