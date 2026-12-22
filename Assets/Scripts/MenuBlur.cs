using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// Will blur the camera image behind the active menu or note.
/// </summary>
public class MenuBlur : MonoBehaviour
{
    private UniversalAdditionalCameraData cameraData;
    private CameraOverrideOption previousSetting;
    private Material blurMaterial;

    public static void AddBackground(GameObject panel, Texture2D room = null)
    {
        if (panel.GetComponent<MenuBlur>() != null) return;

        if (panel.TryGetComponent(out Image background))
        {
            background.enabled = false;
        }

        //Keep the interface in view on both wide and narrow monitors.
        CanvasScaler scaler = panel.GetComponentInParent<CanvasScaler>(true);
        if (scaler != null)
        {
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }

        GameObject glass = new GameObject("Blur", typeof(RectTransform), typeof(RawImage));
        RectTransform rect = glass.GetComponent<RectTransform>();
        rect.SetParent(panel.transform, false);
        rect.SetAsFirstSibling();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        if (room != null) glass.GetComponent<RawImage>().texture = room;
        panel.AddComponent<MenuBlur>();
    }

    private void Awake()
    {
        RawImage glass = transform.Find("Blur").GetComponent<RawImage>();
        Shader shader = Resources.Load<Shader>("SanctumBlur");

        if (shader != null && shader.isSupported && Camera.main != null)
        {

            blurMaterial = new Material(shader);
            //The main menu has its own scene without the hospital.
            if (glass.texture != null)
            {
                blurMaterial.EnableKeyword("MENU_BACKGROUND");
            }
            else
            {
                cameraData = Camera.main.GetUniversalAdditionalCameraData();
            }
            glass.material = blurMaterial;
        }
        else
        {
            glass.color = new Color(0.03f, 0.04f, 0.05f, 0.85f);
        }
    }

    //Only copy the camera image while the player is looking at the UI.
    private void OnEnable()
    {
        if (cameraData == null) return;
        previousSetting = cameraData.requiresColorOption;
        cameraData.requiresColorTexture = true;
    }

    private void OnDisable()
    {
        if (cameraData != null) cameraData.requiresColorOption = previousSetting;
    }

    private void OnDestroy()
    {
        if (blurMaterial != null) Destroy(blurMaterial);
    }
}
