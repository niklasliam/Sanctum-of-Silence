using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Is responsible for the ingame pause menu.
/// </summary>
[DefaultExecutionOrder(100)]
public class PauseMenu : MonoBehaviour
{
    private const string MainMenu = "Main Menu";

    [SerializeField] private GameObject pauseMenuPanel;

    [SerializeField] private GameObject optionsMenuPanel;

    [SerializeField] private Button selectButtonPause;

    [SerializeField] private Button selectButtonOption;

    private bool isPaused = false;

    PlayerControls menu;

    [SerializeField] private float controlsDuration = 9f;
    private ControlsPanel controls;
    private Button controlsButton;
    private PlayerInteraction player;
    private bool introduction;
    private float timeLeft;

    /// <summary>
    /// Will set up the pause menu and show the controls after the game timer starts.
    /// </summary>
    private void Start()
    {
        player = FindObjectOfType<PlayerInteraction>();
        MenuBlur.AddBackground(pauseMenuPanel);
        MenuBlur.AddBackground(optionsMenuPanel);

        ControlsPanel.StyleOptions(optionsMenuPanel);
        foreach (TextMeshProUGUI label in pauseMenuPanel.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            //The old title is a child of the main menu button.
            if (label.text == "Main Menu" && label.fontSize > 40f)
            {
                label.transform.SetParent(pauseMenuPanel.transform, false);
                ControlsPanel.StyleTitle(label, "Paused", 341, 100);
            }
        }
        foreach (Button button in pauseMenuPanel.GetComponentsInChildren<Button>(true))
        {
            string buttonName = button.name.Trim();
            if (buttonName == "Resume-Button") ControlsPanel.StyleButton(button, 183);
            if (buttonName == "Options-Button") ControlsPanel.StyleButton(button, -17);
            if (buttonName == "MainMenu-Button") ControlsPanel.StyleButton(button, -117);
            if (buttonName == "Quit-Button") ControlsPanel.StyleButton(button, -217);
        }

        controlsButton = ControlsPanel.AddButton(pauseMenuPanel.transform, "Controls", 83, OpenControls);
        controls = new ControlsPanel(pauseMenuPanel.transform.parent, CloseControls);
        introduction = true;
        timeLeft = controlsDuration;
        OpenControls();
    }

    private void Update()
    {
        if (introduction)
        {
            //Give the player time to read without using up the game timer.
            timeLeft -= Time.unscaledDeltaTime;
            if (timeLeft <= 0f) CloseControls();
        }
    }

    public void OpenControls()
    {
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 0f;
        Cursor.visible = true;
        controls.Show(introduction);
    }

    public void CloseControls()
    {
        controls.Hide();
        if (introduction)
        {
            introduction = false;
            ResumeGame();
            return;
        }

        //When opened from the pause menu the controls have no time limit.
        pauseMenuPanel.SetActive(true);
        controlsButton.Select();
    }

    void OnEnable()
    {
        //Will initialize the input system for the Menu
        menu = new();
        menu.Enable();
        menu.Player.Menu.performed += Menu;
    }

    void OnDisable()
    {
        //Will deactivate the input system for the Menu
        menu.Player.Menu.performed -= Menu;
        menu.Disable();
    }

    void Menu(InputAction.CallbackContext context)
    {
        ManageMenu();
    }

    public void ManageMenu()
    {
        if (controls == null) return;
        if (controls.IsOpen)
        {
            CloseControls();
            return;
        }

        if (player != null && player.IsReading)
        {
            player.CloseNote();
            return;
        }

        //Don't open the pause menu on top of the victory or game over screen.
        if (Time.timeScale == 0f && !isPaused) return;

        if (optionsMenuPanel.activeSelf)
        {
            Cursor.visible = true;
            ReturnToPauseMenu();
        }
        else if (isPaused)
        {
            Cursor.visible = false;
            ResumeGame();
        }
        else
        {
            Cursor.visible = true;
            PauseGame();
        }
    } 

    /// <summary>
    /// Will resume back to the game.
    /// </summary>
    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f; 
        isPaused = false;
        Cursor.visible = false;
    }

    /// <summary>
    /// Will activate the pause menu.
    /// </summary>
    public void PauseGame()
    {
        pauseMenuPanel.SetActive(true);
        selectButtonPause.Select();

        //freeze time
        Time.timeScale = 0f; 
        isPaused = true;
    }

    /// <summary>
    /// Will load the main menu.
    /// </summary>
    public void LoadMainMenu()
    {
        //Unfreeze time
        Time.timeScale = 1f; 
        SceneManager.LoadScene(MainMenu); 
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

    /// <summary>
    /// Will deactivate the pause menu and activate the options menu. 
    /// </summary>
    public void Options()
    {
        pauseMenuPanel.SetActive(false);  
        optionsMenuPanel.SetActive(true);
        selectButtonOption.Select();
    }

    /// <summary>
    /// Will deactivate the options menu and activate the pause menu. 
    /// </summary>
    public void ReturnToPauseMenu()
    {
        optionsMenuPanel.SetActive(false);
        pauseMenuPanel.SetActive(true);
        selectButtonPause.Select();
    }
}
