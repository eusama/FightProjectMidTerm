using System.Collections;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{

    public GameObject startPanel, inGamePanel, gameOverPanel;
    public TextMeshProUGUI gameOverText, countdownText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPanel.SetActive(true);
        inGamePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        StartCoroutine(Countdown());
    }
    public IEnumerator Countdown()
    {
        countdownText.text = "3";
        yield return new WaitForSeconds(1);
        countdownText.text = "2";
        yield return new WaitForSeconds(1);
        countdownText.text = "1";
        yield return new WaitForSeconds(1);
        countdownText.text = "Fight!!";
        yield return new WaitForSeconds(1);
        startPanel.SetActive(false);
        inGamePanel.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
