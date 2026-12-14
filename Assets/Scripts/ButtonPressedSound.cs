using UnityEngine;
using UnityEngine.UI;
using VContainer;

[RequireComponent(typeof(Button))]
public class ButtonPressedSound : MonoBehaviour
{
    private AudioManager _audioManager;
    private Button _button;
    [Tooltip("ボタン押下時のSE")]
    [SerializeField] private AudioClip _buttonPressedSE;

    [Inject]
    public void Construct(AudioManager audioManager)
    {
        _audioManager = audioManager;
    }

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void Start()
    {
        _button.onClick.AddListener(PlayButtonPressedSE);
    }

    private void PlayButtonPressedSE()
    {
        if (!_buttonPressedSE)
        {
            _audioManager.PlaySE("button_2");
        }
        else
        {
            _audioManager.PlaySE(_buttonPressedSE.name);
        }
    }
}
