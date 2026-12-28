using UnityEngine;

public class ExternalLinkButton : MonoBehaviour
{
    [Header("External Link")]
    [SerializeField] private string url;

    public void OpenLink()
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            Debug.LogWarning("ExternalLinkButton: URL is empty.", this);
            return;
        }

        Application.OpenURL(url);
    }
}