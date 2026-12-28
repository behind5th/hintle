using UnityEngine;
using UnityEngine.UI;

public class ResetConfirmationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject resetConfirmPanel;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Button confirmButton;
    [SerializeField] private SettingsUIController settingsUIController;

    private void Awake()
    {
        cancelButton.onClick.AddListener(ClosePopup);
        confirmButton.onClick.AddListener(ConfirmReset);
    }

    private void OnDestroy()
    {
        cancelButton.onClick.RemoveListener(ClosePopup);
        confirmButton.onClick.RemoveListener(ConfirmReset);
    }

    public void OpenPopup()
    {
        resetConfirmPanel.SetActive(true);
    }

    private void ClosePopup()
    {
        resetConfirmPanel.SetActive(false);
    }

    private void ConfirmReset()
    {
        settingsUIController.ResetAllSettings();
        resetConfirmPanel.SetActive(false);
    }
}