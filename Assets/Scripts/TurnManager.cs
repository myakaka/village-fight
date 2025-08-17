using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{
    // Start is called before the first frame update

    public enum PlayerTurn { Dracula, VanHelsing }
    public PlayerTurn currentTurn = PlayerTurn.Dracula;
    public Text turnText; //현재 턴 표시용 UI 텍스트
    public GameObject cardTextTemplate;
    public Transform handArea;

    public List<Card> deck = new List<Card>();
    //(이거 안씀) public List<Card> hand = new List<Card>();
    public List<Card> draculaHand = new List<Card>();
    public List<Card> vanHelsingHand = new List<Card>();
    public Card draculaPlayedCard = null;
    public Card vanHelsingPlayedCard = null;
    public int draculaWins = 0;
    public int vanHelsingWins = 0;
    public int roundCount = 0;
    public int maxRounds = 3;
    public Text draculaCardText;
    public Text vanHelsingCardText;

    void Start()
    {
        
        InitDeck();
        //DrawCard();
        UpdateTurnUI();

    }

    void InitDeck()
    {
        string[] cardNames = { "Bat Strike", "Dark Mist", "Holy Water", "Crucifix", "Blood Drain", "Night Slash", "Garlic Shield" };
        int[] powers = { 2, 3, 1, 4, 2, 3, 2 };

        for (int i = 0; i < cardNames.Length; i++)
        {
            deck.Add(new Card(cardNames[i], powers[i]));
        }

        Debug.Log("Deck initialized. Total: " + deck.Count);

    }



    public void DrawCardForCurrentPlayer()
    {
        
        if (deck.Count <= 0)
        {
            /*
             drawn = deck[0];
             deck.RemoveAt(0);
             hand.Add(drawn);

             Debug.Log("Draw " + drawn.ToString());
             Debug.Log("Current hand size:" + hand.Count);

             GameObject cardUI = Instantiate(cardTextTemplate, handArea);
             cardUI.SetActive(true);
             cardUI.GetComponent<Text>().text = drawn.ToString();
            
            Card drawn = deck[0];
            deck.RemoveAt(0);


            if(currentTurn ==PlayerTurn.Dracula)
            {
                draculaHand.Add(drawn);
                Debug.Log("Dracula drew :" + drawn.ToString());
            }
            else
            {
                vanHelsingHand.Add(drawn);
                Debug.Log("vanHelsingHand drew :" + drawn.ToString());
            }
            */
            Debug.Log("Deck is empty!");
            return;
        }
        Card drawn = deck[0];
        deck.RemoveAt(0);
        if(currentTurn == PlayerTurn.Dracula)
        {
            draculaHand.Add(drawn);
            

        }
        else
        {
            vanHelsingHand.Add(drawn);
        }
        RefreshHandUI();
        Debug.Log("현재 턴: " + currentTurn.ToString() + "-> 카드드로우:" + drawn.ToString());

    }

    public void PlayCard(int handIndex)
    {
        if(currentTurn == PlayerTurn.Dracula)
          {
           if(handIndex >= 0 && handIndex < draculaHand.Count)
            {
                draculaPlayedCard = draculaHand[handIndex];
                draculaHand.RemoveAt(handIndex);
                draculaCardText.text = draculaPlayedCard.ToString();
                Debug.Log("Dracula plays:" + draculaPlayedCard.ToString());
            }
           else
            {
                Debug.Log("Invalid card index for Dracula!");
            }
          }
        else if(currentTurn == PlayerTurn.VanHelsing)
        {
            if(handIndex >=0 && handIndex < vanHelsingHand.Count)
            {
                vanHelsingPlayedCard = vanHelsingHand[handIndex];
                vanHelsingHand.RemoveAt(handIndex);
                vanHelsingCardText.text = vanHelsingPlayedCard.ToString();
                Debug.Log("Van Helsing plays: " + vanHelsingPlayedCard.ToString());

            }
            else 
            {
                Debug.Log("Invalid card index for Van Helsing!");
            }
        }
        RefreshHandUI();
    }
    public void ResolveBattle()
    {
        // 둘 다 카드를 냈는지 확인
        if (draculaPlayedCard == null || vanHelsingPlayedCard == null)
        {
            Debug.Log("양쪽 모두 카드가 내려져야 전투를 시작할 수 있습니다.");
            return;
        }

        int draculaPower = draculaPlayedCard.power;
        int vanHelsingPower = vanHelsingPlayedCard.power;

        if (draculaPower > vanHelsingPower)
        {
            Debug.Log(" Dracula wins the battle!");
            draculaWins++;
        }
        else if (draculaPower < vanHelsingPower)
        {
            Debug.Log(" Van Helsing wins the battle!");
            vanHelsingWins++;
        }
        else
        {
            Debug.Log("It's a draw!");

        }

        roundCount++;
        Debug.Log("현재 점수-> Dracula: " + draculaWins + "/ Van Helsing: " + vanHelsingWins);

        //  전투존 텍스트 초기화
        draculaCardText.text = "";
        vanHelsingCardText.text = "";

        // 전투 후 배틀존 비우기
        draculaPlayedCard = null;
        vanHelsingPlayedCard = null;
        if (roundCount >= maxRounds)
        {
            if (draculaWins > vanHelsingWins)
            {
                Debug.Log(" Dracula wins the game!");
            }
            else if (draculaWins < vanHelsingWins)
            {
                Debug.Log(" Van Helsing wins the game!");
            }
            else
            {
                Debug.Log(" The game ends in a draw!");
            }

            

           
        }
    }

    public void PlayFirstCard()
    {
        PlayCard(0); // 첫 번째 카드를 낸다
    }
    public void RefreshHandUI()
    {
        // 먼저 기존 카드 텍스트 다 제거
        List<GameObject> toDelete = new List<GameObject>();
        foreach (Transform child in handArea)
        {
            // 원본 템플릿은 지우면 안 됨!
            if (child.gameObject == cardTextTemplate)
                continue;

            toDelete.Add(child.gameObject);
        }

        foreach (GameObject go in toDelete)
        {
            Destroy(go);
        }

        List<Card> currentHand = (currentTurn == PlayerTurn.Dracula) ? draculaHand : vanHelsingHand;

        for (int i = 0; i < currentHand.Count; i++)
        {
            GameObject cardUI = Instantiate(cardTextTemplate, handArea);
            cardUI.SetActive(true);
            cardUI.GetComponentInChildren<Text>().text = currentHand[i].ToString();

            // 클릭 이벤트 연결
            CardUI cardUIScript = cardUI.GetComponent<CardUI>();
            cardUIScript.cardIndex = i;
            cardUIScript.turnManager = this;
        }
    }
    public void EndTurn()
    {
        currentTurn = (currentTurn == PlayerTurn.Dracula) ? PlayerTurn.VanHelsing : PlayerTurn.Dracula;
        UpdateTurnUI();

        RefreshHandUI(); //턴 바뀌면 현재 턴 플레이어 손패만 다시 표시

    }
    // Update is called once per frame
    public void RestartGame()
    {
        // 기본 변수 초기화
        draculaWins = 0;
        vanHelsingWins = 0;
        roundCount = 0;
        currentTurn = PlayerTurn.Dracula;

        // 카드 관련 초기화
        deck.Clear();
        draculaHand.Clear();
        vanHelsingHand.Clear();
        draculaPlayedCard = null;
        vanHelsingPlayedCard = null;

        // 덱 다시 만들기
        InitDeck();

        // 드로우 다시 테스트해보고 싶다면 아래도 추가 가능
         DrawCardForCurrentPlayer();

        Debug.Log(" 게임이 재시작되었습니다!");
    }
    void UpdateTurnUI()
    {
        turnText.text = "Current Turn:" + currentTurn.ToString();
    }
}
