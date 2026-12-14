using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ボタンを押したときに小さくなるボタンにアタッチする
/// </summary>
public class ButtonPressedAnimation : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Vector2 _originalScale;
    private Vector2 _pressedScale = new Vector2(0.9f, 0.9f);
    private Button _button;

    private void Awake()
    {
        _originalScale = transform.localScale;
        _button = GetComponent<Button>();
    }

    // ボタンが押されたとき
    public void OnPointerDown(PointerEventData eventData)
    {
        if (_button.isActiveAndEnabled == false || _button.interactable == false) return;
        transform.localScale = Vector2.Scale(_originalScale, _pressedScale);
    }

    // ボタンから指やマウスが離れたとき
    public void OnPointerUp(PointerEventData eventData)
    {
        transform.localScale = _originalScale;
    }
}
