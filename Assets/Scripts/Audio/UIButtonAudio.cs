using UnityEngine;
using UnityEngine.UI;

public class UIButtonAudio : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private ControlType controlType = ControlType.Button;
    [SerializeField] private SoundType soundType = SoundType.UIClick;

    [Header("References")]
    [SerializeField] private Button targetButton;
    [SerializeField] private Toggle targetToggle;

    private void OnEnable()
    {
        switch (controlType)
        {
            case ControlType.Button:
                if (targetButton == null)
                    targetButton = GetComponent<Button>();

                if (targetButton != null)
                    targetButton.onClick.AddListener(PlaySound);

                break;
            case ControlType.Toggle:
                if (targetToggle == null)
                    targetToggle = GetComponent<Toggle>();

                if (targetToggle != null)
                    targetToggle.onValueChanged.AddListener(OnToggleChanged);

                break;
        }



    }

    private void OnDisable()
    {
        if (targetButton != null)
            targetButton.onClick.RemoveListener(PlaySound);

        if (targetToggle != null)
            targetToggle.onValueChanged.RemoveListener(OnToggleChanged);
    }

    private void OnToggleChanged(bool isOn)
    {
        PlaySound();
    }

    private void PlaySound()
    {
        if (AudioManager.Instance == null)
            return;

        switch (soundType)
        {
            case SoundType.UIClick:
                AudioManager.Instance.PlayUIClick(); break;
            case SoundType.InputTap:
                AudioManager.Instance.PlayInputTap(); break;
        }
    }
}

public enum SoundType
{
    UIClick, InputTap
}

public enum ControlType
{
    Button, Toggle
}