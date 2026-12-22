using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

/// <summary>
/// Will manage the times that will go down
/// and make the player lose if he runs out of time.
/// </summary>
public class GameTimer : MonoBehaviour
{
    private const string MainMenu = "Main Menu";

    //20 minutes
    [SerializeField] private float gameTime = 1200f; 

    [SerializeField] private float timer;

    [SerializeField] private GameObject gameOverScreenPanel;

    [SerializeField] private Button selectButton;

    [SerializeField] private AudioClip firstTikTok;

    [SerializeField] private AudioClip secondTikTok;

    [SerializeField] private AudioClip thirdTikTok;

    [SerializeField] private AudioClip gameOverSound;

    [SerializeField] private AudioSource audioSource;

    private bool isPlaying = false;
    void Start()
    {
        //To reset the game
        ResetGame();
    }

    void Update()
    {
            if (timer > 0)
            {
            //Makes the time go down
                timer = timer - Time.deltaTime;
            }
            else
            {
                GameOver();
            }

        SoundTimer();
    }

    void GameOver()
    {
        gameOverScreenPanel.SetActive(true);
        selectButton.Select();
        if (!isPlaying)
        {
            audioSource.PlayOneShot(gameOverSound);
            isPlaying = true;
        }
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

    // Method to reset the game
    void ResetGame()
    {
        //To reset the timer
        timer = gameTime; 
        gameOverScreenPanel.SetActive(false); 
        Time.timeScale = 1f;
    }

    /// <summary>
    /// Plays the sounds to notify the
    /// player, that he is running out of time.
    /// </summary>
    void SoundTimer()
    {
        if (timer <= 300f && timer >= 299f && !audioSource.isPlaying)
        {
            audioSource.PlayOneShot(thirdTikTok);
        }
        if (timer <= 600f && timer >= 599f && !audioSource.isPlaying)
        {
            audioSource.PlayOneShot(secondTikTok);
        }
        if (timer <= 900f && timer >= 899f && !audioSource.isPlaying)
        {
            audioSource.PlayOneShot(firstTikTok);
        }
    }
}
