using UnityEngine;
using UnityEngine.UI;

public class AlternativePaletteController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Toggle alternativePaletteToggle;
    [SerializeField] private GameObject paletteEditor;

    private void OnEnable()
    {
        if (alternativePaletteToggle == null)
            return;

        alternativePaletteToggle.onValueChanged.AddListener(OnToggleChanged);

        RefreshUI();
    }

    private void OnDisable()
    {
        if (alternativePaletteToggle != null)
            alternativePaletteToggle.onValueChanged.RemoveListener(OnToggleChanged);
    }

    private void Start()
    {
        RefreshUI();
    }

    private void OnToggleChanged(bool isOn)
    {
        SettingsManager.Instance.SetAlternativePaletteEnabled(isOn);
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (SettingsManager.Instance == null)
            return;

        bool isEnabled = SettingsManager.Instance.AlternativePaletteEnabled;

        alternativePaletteToggle.SetIsOnWithoutNotify(isEnabled);
        paletteEditor.SetActive(isEnabled);
    }
}