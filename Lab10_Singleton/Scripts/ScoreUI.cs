using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    private IEnumerator Start()
    {
        Refresh();
        yield return null; // Дочекатися видалення дублікатів.
        Debug.Log($"Managers: Game={FindObjectsOfType<GameManager>().Length}, " +
                  $"Audio={FindObjectsOfType<AudioManager>().Length}, " +
                  $"Settings={FindObjectsOfType<SettingsManager>().Length}");
    }
    public void AddPoints(int value)
    {
        GameManager.Instance.AddScore(value);
        Refresh();
    }
    private void Refresh() => scoreText.text = "Score: " + GameManager.Instance.Score;
    public void ReloadScene() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
