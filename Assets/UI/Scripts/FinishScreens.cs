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

    private void Start()
    {
        GameInstance.Instance.StopLevelCoroutine();
        Debug.Log("Vidas al abrir la pantalla final: " + GameInstance.Instance.GetLives());
        mainText.text = GameInstance.Instance.GetGameOverText();
        secondButtonText.text = GameInstance.Instance.GetButtonText();
        finishMessage.text = GameInstance.Instance.GetFinishMessage();
        if (GameInstance.Instance.GetLives() <= 0)
        {
            Debug.Log("Antes de llamar al reseteo");
            GameInstance.Instance.ResetStats();
        }
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(menuSceneName);
    }

    public void Retry()
    {
        GameInstance.Instance.RestartCoroutine();
        SceneManager.LoadScene(gameSceneName);
    }
}
