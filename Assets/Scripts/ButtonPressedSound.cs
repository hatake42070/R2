using UnityEngine;
using VContainer;
using UnityEngine.UI;

public class ButtonPressedSound : MonoBehaviour
{
    private AudioManager _audioManager;
    private ButtonEvent _buttonEvent;
    private Button _button;
    [Tooltip("ƒ{ƒ^ƒ“‚ª‰Ÿ‚³‚ê‚½‚Æ‚«‚Ì‰¹")]
    [SerializeField] private AudioClip _buttonPressedSE;

    [Inject]
    public void Construct(AudioManager audioManager)
    {
        _audioManager = audioManager;
    }

    private void Awake()
    {
        if(GetComponent<ButtonEvent>())
        {
            _buttonEvent = GetComponent<ButtonEvent>();
        }
        //_button = GetComponent<Button>();
    }

    private void Start()
    {
        if(_buttonEvent)
        {
            _button = _buttonEvent.Button;
        }
        else
        {
            _button = GetComponent<Button>();
        }
        if (_button) _button.onClick.AddListener(PlayButtonPressedSE);
    }

    private void PlayButtonPressedSE()
    {
        if(!_buttonPressedSE)
        {
            _audioManager.PlaySE("button_2");
        }
        else
        {
            _audioManager.PlaySE(_buttonPressedSE.name);
        }
    }
}
