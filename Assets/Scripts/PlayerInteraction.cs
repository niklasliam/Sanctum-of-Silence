using NavKeypad;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Will manage the player Interaction,
/// that uses the input system for interacting
/// with different gameobjects.
/// </summary>
public class PlayerInteraction : MonoBehaviour
{
    private const string Empty = "";

    //The Raycast-Distance
    [SerializeField] private float rayDistance = 2f;
    //Each interactable object needs to be in this Layer
    [SerializeField] private LayerMask interactableLayer;
    private bool hasKey = false;
    private bool hasValve = false;
    private GameObject activeNoteCanvas;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource pipeSource;
    //An array for two different note sounds
    [SerializeField] private AudioClip[] noteSounds;
    [SerializeField] private AudioClip keySound;
    [SerializeField] private AudioClip valveSound;
    [SerializeField] private AudioClip placeValeSound;
    [SerializeField] private AudioClip rotatingValveSound;
    [SerializeField] private AudioClip pipeSound;
    //The object that needs to be interacted with in order to win
    [SerializeField] private GameVictory gameVictoryObject;
    //Input system for interaction
    PlayerControls interaction;

    [SerializeField] private Image interactionDot;
    private RawImage glow;
    private Texture2D glowTexture;
    public bool IsReading => activeNoteCanvas != null;

    private void Start()
    {
        if (interactionDot == null)
        {
            interactionDot = GameObject.Find("InteractionDot-Panel")?.GetComponent<Image>();
        }

        if (interactionDot == null) return;

        //Place a soft red glow behind the interaction dot.
        interactionDot.raycastTarget = false;
        glow = new GameObject("Interaction Glow", typeof(RectTransform)).AddComponent<RawImage>();
        glow.rectTransform.SetParent(interactionDot.transform.parent, false);
        glow.rectTransform.SetSiblingIndex(interactionDot.transform.GetSiblingIndex());
        glow.rectTransform.sizeDelta = new Vector2(36, 36);
        glow.raycastTarget = false;
        glowTexture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        glowTexture.wrapMode = TextureWrapMode.Clamp;
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));
                float intensity = Mathf.Clamp01(1f - distance / 15.5f);
                glowTexture.SetPixel(x, y, new Color(1f, 1f, 1f, intensity * intensity));
            }
        }
        glowTexture.Apply(false, true);
        glow.texture = glowTexture;
        glow.color = new Color(1f, 0.04f, 0.02f, 0.85f);
        glow.enabled = false;
    }

    /// <summary>
    /// Will check the same distance and layer for the dot and the interaction.
    /// </summary>
    private bool FindInteraction(out RaycastHit hit)
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        if (!Physics.Raycast(ray, out hit, rayDistance, interactableLayer)) return false;

        Collider target = hit.collider;
        return target.TryGetComponent<Key>(out _) ||
               target.TryGetComponent<ValveCollectible>(out _) ||
               target.TryGetComponent<KeypadButton>(out _) ||
               target.TryGetComponent<Keypad>(out _) ||
               target.TryGetComponent<GameVictory>(out _) ||
               (target.TryGetComponent<Note>(out var note) && note.GetNoteCanvas() != null) ||
               (hasKey && target.TryGetComponent<Lock>(out _)) ||
               (hasValve && target.TryGetComponent<ValveHidden>(out _));
    }

    private void LateUpdate()
    {
        if (interactionDot == null) return;

        interactionDot.enabled = !IsReading && Time.timeScale > 0f;
        bool canInteract = interactionDot.enabled && FindInteraction(out _);
        interactionDot.color = canInteract ? new Color(1f, 0.08f, 0.04f) : Color.white;
        glow.enabled = canInteract;
    }

    private void OnDestroy()
    {
        if (glow != null) Destroy(glow.gameObject);
        if (glowTexture != null) Destroy(glowTexture);
    }

    void OnEnable()
    {
        //Will initialize the input system for interaction
        interaction = new();
        interaction.Enable();
        interaction.Player.Interaction.performed += Interaction;
    }

    void OnDisable()
    {
        //Will deactivate the input system for interaction
        interaction.Player.Interaction.performed -= Interaction;
        interaction.Disable();
    }

    #region Interaction System
    /// <summary>
    /// To interact with the interactable gameobjects, 
    /// across the whole game.
    /// </summary>
    void Interaction(InputAction.CallbackContext context)
    {
        //The same input opens and closes the note.
        if (IsReading)
        {
            CloseNote();
            return;
        }

        if (Time.timeScale == 0f) return;

        if (FindInteraction(out RaycastHit hit))
        {
            //To manage the collection of the keys
            Key key = hit.collider.GetComponent<Key>();
            if (key != null)
            {
                key.CollectKey();
                audioSource.PlayOneShot(keySound);

                //The player now has the key
                hasKey = true;
                return;
            }

            //To manage the locks (invisible walls)
            Lock wall = hit.collider.GetComponent<Lock>();
            //The player needs to have a key, to unlock a door
            if (wall != null && hasKey)
            {
                wall.DestroyLock();
                //The user now has used and therefore lost the key
                hasKey = false;
                return;
            }

            //To interact with the keypad from the assets I downloaded
            Keypad keypad = hit.collider.GetComponent<Keypad>();
            if (keypad != null)
            {
                keypad.AddInput(Empty);
            }

            //To interact with the keypad buttons from the assets I downloaded
            KeypadButton button = hit.collider.GetComponent<KeypadButton>();
            if (button != null)
            {
                button.PressButton();
                return;
            }

            //To collect the hidden valve that needs to be put on the pipe
            ValveCollectible valve = hit.collider.GetComponent<ValveCollectible>();
            if (valve != null)
            {
                valve.Collect();
                audioSource.PlayOneShot(valveSound);
                //The player now has the valve
                hasValve = true;
                return;
            }

            //When the player stands in front of the pipe,
            //where the valve is missing and interacts,
            //the valve won't be hidden anymore
            ValveHidden target = hit.collider.GetComponent<ValveHidden>();
            if (target != null && hasValve)
            {
                target.ShowValve();
                pipeSource.PlayOneShot(placeValeSound);
                pipeSource.PlayOneShot(rotatingValveSound);
                pipeSource.PlayOneShot(pipeSound);
                //Player placed and therefore lost the valve
                hasValve = false;
                return;
            }

            //To interact with the notes that are spread
            //across the whole game
            Note note = hit.collider.GetComponent<Note>();
            if (note != null)
            {
                OpenNote(note.GetNoteCanvas());
                return;
            }

            //To check if the player interacted with the victory object (final note)
            GameVictory victoryObject = hit.collider.GetComponent<GameVictory>();
            if (victoryObject != null)
            {
                //Initiate the Victory screen
                gameVictoryObject.TriggerVictory();
            }
        }
    }
    #endregion

    #region Note System
    /// <summary>
    /// This  video helped me with my note system:
    /// https://youtu.be/cMTCx4_5Jqc?si=svzQpOEd0ms6FfoQ
    /// </summary>

    /// <summary>
    /// Is responsible for opening the note and activating,
    /// the fitting note-canvas.
    /// </summary>
    private void OpenNote(GameObject noteCanvas)
    {
        if (noteCanvas != null)
        {
            PlayRandomNoteSound(); 
            //Center the paper itself, so that the text keeps its original margins.
            RectTransform paper = noteCanvas.transform.Find("Image") as RectTransform;
            if (paper != null)
            {
                paper.anchorMin = paper.anchorMax = paper.pivot = Vector2.one * 0.5f;
                paper.anchoredPosition = Vector2.zero;
                paper.localScale = Vector3.one * 0.93f;

                //Keep longer notes inside the edges of the paper.
                TextMeshProUGUI text = paper.GetComponentInChildren<TextMeshProUGUI>(true);
                if (text != null && !text.enableAutoSizing)
                {
                    text.fontSizeMax = text.fontSize;
                    text.fontSizeMin = 18f;
                    text.enableAutoSizing = true;
                }
            }

            Transform background = noteCanvas.transform.Find("Background");
            if (background != null) MenuBlur.AddBackground(background.gameObject);

            noteCanvas.SetActive(true);
            Time.timeScale = 0f;
            activeNoteCanvas = noteCanvas; // saves the active note canvas
        }
    }

    /// <summary>
    /// Is responsible for closing the active note.
    /// </summary>
    public void CloseNote()
    {
        if (activeNoteCanvas != null)
        {
            PlayRandomNoteSound();
            activeNoteCanvas.SetActive(false);
            Time.timeScale = 1f;
            activeNoteCanvas = null; // resets
        }
    }

    /// <summary>
    /// Will initiate an index to play either one 
    /// of two note sound for variaty,
    /// by chosing a sound by random chance.
    /// </summary>
    private void PlayRandomNoteSound()
    {

        int randomIndex = Random.Range(0, noteSounds.Length); 
        audioSource.PlayOneShot(noteSounds[randomIndex]);   
    }
    #endregion
}
