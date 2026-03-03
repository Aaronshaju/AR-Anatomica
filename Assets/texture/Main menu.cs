using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void ExploreAR()
    {
        SceneManager.LoadScene("AR book scene"); // Load the AR book scene
    }

    public void StartQuiz()
    {
        SceneManager.LoadScene("QuizScene"); // Load the quiz scene
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game");
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false; // Quit the game in the Unity Editor
#else
        Application.Quit(); // Quit the game in standalone builds
#endif
    }
}