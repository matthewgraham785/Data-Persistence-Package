using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    [SerializeField] private TMP_InputField playerNameInput;

    public static string PlayerName { get; private set; } = "Player";

    public void StartGame()
    {
        string enteredName = playerNameInput.text.Trim();
        PlayerName = string.IsNullOrEmpty(enteredName) ? "Player" : enteredName;

        SceneManager.LoadScene("main");
    }
}