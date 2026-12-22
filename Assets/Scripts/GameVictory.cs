using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Is responsible for managing the victory of the game.
/// </summary>
public class GameVictory : MonoBehaviour
{
    private const string MainMenu = "Main Menu";

    [SerializeField] private GameObject victoryScreenPanel;

    [SerializeField] private Button selectButton;

    private bool victory = false; 

    void Start()
    {
        //The victrory panel is deactivated in the beginning 
        victoryScreenPanel.SetActive(false); 
    }

    public void TriggerVictory()
    {
        //So that the victory can't trigger multiple times
        if (victory) 
        {
            return; 
        } 
        //Initialize victory sequence
        victory = true; 
        victoryScreenPanel.SetActive(true);
        selectButton.Select();
        Cursor.visible = true;
        Time.timeScale = 0f; 
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(MainMenu); 
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
Application.Quit();
#endif
    }
}

