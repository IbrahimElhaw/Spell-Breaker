using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject resultPanel;
    public TMP_Text resultText;
    public bool gameover = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void LoseGame()
    {
        gameover = true;
        ShowResult("YOU LOSE");
        StartCoroutine(RestartSequenceCo());
    }

    public void WinGame()
    {
        gameover = true;
        ShowResult("YOU WIN");
        StartCoroutine(RestartSequenceCo());

    }

    private IEnumerator RestartSequenceCo()
    {
        yield return new WaitForSeconds(3.0f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ShowResult(string message)
    {
        resultText.text = message;
        resultPanel.SetActive(true);
    }
}