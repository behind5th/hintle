using UnityEngine;
using UnityEngine.UI;

public class NumberKeyUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image backgroundImage;

    [Header("Digit")]
    [SerializeField, Range(0, 9)] private int digit;

    private bool isUsed;
    private Color originalColor;
    private static readonly Color UsedColor = new Color32(165, 170, 179, 255);

    public int Digit => digit;

    private void Awake()
    {
        if (backgroundImage == null)
        {
            backgroundImage = GetComponent<Image>();

            Debug.LogError("NumberKeyUI: Background Image not assigned.", this);

            enabled = false;
            return;
        }

        originalColor = backgroundImage.color;
    }

    private void OnEnable()
    {
        RefreshVisual();
    }

    public void SetUsed()
    {
        if (isUsed)
            return;

        isUsed = true;
        RefreshVisual();
    }

    public void ResetUsed()
    {
        if (!isUsed)
            return;

        isUsed = false;
        RefreshVisual();
    }

    private void RefreshVisual()
    {
        if (backgroundImage == null)
            return;

        backgroundImage.color = isUsed ? UsedColor : originalColor;
    }
}