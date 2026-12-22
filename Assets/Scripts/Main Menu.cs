using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// This class has the logic,
/// for the main menu navigation.
/// </summary>
public class MainMenu : MonoBehaviour
{
    private const string Game = "Game";

    [SerializeField] private GameObject mainMenuPenal;

    [SerializeField] private GameObject optionsPanel;

    [SerializeField] private Button selectButtonMainMenu;

    [SerializeField] private Button selectButtonOption;

    //To show the mouse cursor
    private void Awake()
    {
        Cursor.visible = true;
        PrepareMenu(mainMenuPenal);
        PrepareMenu(optionsPanel);
        ControlsPanel.StyleOptions(optionsPanel);
        foreach (TextMeshProUGUI label in mainMenuPenal.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (label.text == "The Sanctum of Silence")
            {
                ControlsPanel.StyleTitle(label, label.text, 244, 140);
            }
        }
        selectButtonMainMenu.Select();
    }

    /// <summary>
    /// Will replace the black screen behind the menu with a blurred view of the starting room.
    /// </summary>
    private void PrepareMenu(GameObject panel)
    {
        Transform background = panel.transform.Find("Image");
        if (background != null) background.gameObject.SetActive(false);
        MenuBlur.AddBackground(panel, Resources.Load<Texture2D>("SanctumRoom"));
        foreach (Button button in panel.GetComponentsInChildren<Button>(true))
        {
            ControlsPanel.StyleButton(button, button.GetComponent<RectTransform>().anchoredPosition.y * 0.65f - 18f);
        }
    }

    /// <summary>
    /// Will make the options menu visible
    /// and the main menu invisible.
    /// </summary>
    public void Options()
    {
        mainMenuPenal.SetActive(false);  
        optionsPanel.SetActive(true);
        selectButtonOption.Select();
    }

    /// <summary>
    /// Will make the main menu visible
    /// and the options menu invisible.
    /// </summary>
    public void Return()
    {
        optionsPanel.SetActive(false);
        mainMenuPenal.SetActive(true);
        selectButtonMainMenu.Select();
    }

    /// <summary>
    /// Will load the game.
    /// </summary>
    public void StartGame()
    {
        SceneManager.LoadScene(Game); 
    }

    /// <summary>
    /// When using the Unity Editor, it will close Playmode.
    /// When using the real application, it will close the program.
    /// </summary>
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
Application.Quit();
#endif
    }
}
