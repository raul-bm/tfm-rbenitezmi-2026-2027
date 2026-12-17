using UnityEngine;
using UnityEngine.UI;

public class WordPresenter : MonoBehaviour
{
    [Header("Imagen")]
    [SerializeField] private Image wordImage;
    [SerializeField] private Button wordImageButton;

    [Header("Imagen ampliada")]
    [SerializeField] private GameObject zoomPanel;
    [SerializeField] private Image zoomImage;
    [SerializeField] private Button zoomPanelButton;

    [Header("Audio")]
    [SerializeField] private AudioSource wordAudioSource;

    private PlayableWord current;

    private void Awake()
    {
        wordImageButton.onClick.AddListener(OpenZoom);
        zoomPanelButton.onClick.AddListener(CloseZoom);
        zoomPanel.SetActive(false);
    }

    public void Show(PlayableWord word)
    {
        current = word;

        wordImage.sprite = word.image;
        wordImage.enabled = word.image != null;
        wordImage.preserveAspect = true;

        CloseZoom();
        PlayAudio();
    }

    public void Stop()
    {
        current = null;
        wordAudioSource.Stop();
        CloseZoom();
    }

    public void PlayAudio()
    {
        if (current == null || current.audio == null) return;
        wordAudioSource.Stop();
        wordAudioSource.clip = current.audio;
        wordAudioSource.Play();
        AudioService.Instance.DownMusicVolumeWhenTalk(current.audio.length + 0.3f);
    }

    private void OpenZoom()
    {
        Debug.Log("Open zoom");

        if (current == null || current.image == null) return;

        GameManager.Instance.NotifyImageZoom();

        zoomImage.sprite = current.image;
        zoomImage.preserveAspect = true;
        zoomPanel.transform.SetAsLastSibling();
        zoomPanel.SetActive(true);

        if (!wordAudioSource.isPlaying)
            PlayAudio();
    }

    private void CloseZoom()
    {
        GameManager.Instance.NotifyImageNotZoom();
        zoomPanel.SetActive(false);
    }
}
