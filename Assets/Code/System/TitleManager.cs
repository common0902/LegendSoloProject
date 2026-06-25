using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private string inGameSceneName = "InGame"; // 인스펙터에서 씬 이름 지정

    public void StartGame()
    {
        if (StarTransition.Instance != null)
            StarTransition.Instance.PlayTransition(
                midAction: () =>
                {
                    Time.timeScale = 1f;                    // 배속 잔재 제거
                    SceneManager.LoadScene(inGameSceneName);
                });
        else
            SceneManager.LoadScene(inGameSceneName);        // 폴백
    }
}