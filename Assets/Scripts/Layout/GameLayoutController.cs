using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class GameLayoutController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform gamePanel;
    [SerializeField] private LayoutElement controlsLayout;

    [Header("Controls Height")]
    [SerializeField] private float portraitHeight = 400f;
    [SerializeField] private float landscapeHeight = 290f;
    [SerializeField] private float minimumHeight = 250f;

    [Header("Transition Range")]
    [SerializeField] private float landscapeAspectRatio = 1f;
    [SerializeField] private float portratiAspectRatio = 0.75f;

    private Vector2 previousPanelSize;

    private void Awake()
    {
        if (gamePanel == null)
            gamePanel = GetComponent<RectTransform>();

        if (controlsLayout == null)
        {
            Debug.LogError("GameLayoutController: ControlsArea LayoutElement is missing.", this);

            enabled = false;
        }
    }

    private void OnEnable()
    {
        UpdateLayout();
    }

    private void Update()
    {
        if (gamePanel.rect.size != previousPanelSize)
            UpdateLayout();
    }

    private void UpdateLayout()
    {
        if (gamePanel == null || controlsLayout == null)
            return;




        float width = Screen.width;
        float height = Screen.height;

        if (width <= 0f || height <= 0f)
            return;

        float aspectRatio = width / height;



        float target = Mathf.InverseLerp(landscapeAspectRatio, portratiAspectRatio, aspectRatio);

        float targetHeight = Mathf.Lerp(landscapeHeight, portraitHeight, target);

        targetHeight = Mathf.Max(minimumHeight, targetHeight);

        controlsLayout.preferredHeight = targetHeight;

        previousPanelSize = gamePanel.rect.size;
    }
}