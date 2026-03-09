using System;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private GameObject crossArrowObject;
    [SerializeField] private GameObject circleArrowObject;
    [SerializeField] private GameObject crossYouTextObject;
    [SerializeField] private GameObject circleYouTextObject;

    private void Awake()
    {
        crossArrowObject.SetActive(false);
        circleArrowObject.SetActive(false);
        crossYouTextObject.SetActive(false);
        circleYouTextObject.SetActive(false);
    }

    private void Start()
    {
        GameManager.Instance.OnGameStarted += GameManager_OnGameStarted;
        GameManager.Instance.OnCurrentPlayablePlayerTypeChanged += GameManager_OnCurrentPlayablePlayerTypeChanged;
    }

    private void GameManager_OnCurrentPlayablePlayerTypeChanged(object sender, EventArgs e)
    {
        UpdateCurrentArrow();
    }

    private void GameManager_OnGameStarted(object sender, System.EventArgs e)
    {
        if (GameManager.Instance.GetLocalPlayerType() == GameManager.PlayerType.Cross)
        {
            crossYouTextObject.SetActive(true);
        }
        else
        {
            circleYouTextObject.SetActive(true);
        }

        UpdateCurrentArrow();
    }

    private void UpdateCurrentArrow()
    {
        if (GameManager.Instance.GetCurrentPlayablePlayerType() == GameManager.PlayerType.Cross)
        {
            crossArrowObject.SetActive(true);
            circleArrowObject.SetActive(false);
        }
        else
        {
            crossArrowObject.SetActive(false);
            circleArrowObject.SetActive(true);
        }
    }
}
