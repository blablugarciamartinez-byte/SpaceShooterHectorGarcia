using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FinishScreens : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private string menuSceneName;
    [SerializeField] private string gameSceneName;
    [SerializeField] private TMP_Text mainText;
    [SerializeField] private TMP_Text secondButtonText;
    [SerializeField] private TMP_Text finishMessage;
    private bool IsGameOver = false;

    private void Start()
    {
        mainText.text = GameInstance.Instance.GetGameOverText();
        secondButtonText.text = GameInstance.Instance.GetButtonText();
        finishMessage.text = GameInstance.Instance.GetFinishMessage();
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(menuSceneName);
    }

    public void Retry()
    {
        if (IsGameOver)
        {
            GameInstance.Instance.Reset();
        }
        SceneManager.LoadScene(gameSceneName);
    }
}
