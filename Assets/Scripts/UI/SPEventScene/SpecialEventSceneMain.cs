using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SpecialEventSceneMain : MonoBehaviour
{
    public TMP_Text Text;
    public TMP_Text descriptionText;
    public Button acceptButton;
    public Button refuseButton;
    public Button continueButton;

    SpecialEvent specialEvent;

    void Start()
    {

        specialEvent = GameData.EventPool[UnityEngine.Random.Range(0, GameData.EventPool.Count)];
        continueButton.gameObject.SetActive(false);
        acceptButton.gameObject.SetActive(true);
        refuseButton.gameObject.SetActive(true);

        Text.text = specialEvent.text;
        descriptionText.text = specialEvent.description;
    }

    public void acceptButtonOnClick()
    {
        specialEvent.Execute();

        continueButton.gameObject.SetActive(true);
        acceptButton.gameObject.SetActive(false);
        refuseButton.gameObject.SetActive(false);
    }

    //拒绝和继续效果相同
    public void continueButtonOnClick()
    {
        SceneManager.LoadScene("LevelMapScene");
    }
}
