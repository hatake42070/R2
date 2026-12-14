using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonPressedColor : MonoBehaviour
{
    [SerializeField] private Color32 _buttonPressedColor = new Color32(150, 150, 150, 255);
    private Button _button;
    private bool _isDimmed;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(SetDimmed);
    }


    /// <summary>
    ///  ボタンのinteractableをここに書くかほかに書くかを考える。
    ///  外部から解除される可能性もある。
    /// </summary>
    public void SetDimmed()
    {
        if (_isDimmed)
        {
            _button.image.color = _buttonPressedColor;
            _isDimmed = !_isDimmed;
            _button.interactable = _isDimmed;
        }
        else
        {
            _button.image.color = new Color32(255, 255, 255, 255);
            _isDimmed = !_isDimmed;
            _button.interactable = _isDimmed;
        }
    }
}