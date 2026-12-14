using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ボタンにアタッチしてボタンが押されたときにイベントを通知して知らせる
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonEvent : MonoBehaviour
{
    public event Action WasButtonPressed;

    public Button Button { get; private set; }

    private void Awake()
    {
        // ボタンコンポーネントを取得
        Button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        Button.onClick.AddListener(RaiseButtonPressed);
    }

    private void OnDisable()
    {
        Button.onClick.RemoveListener(RaiseButtonPressed);
    }

    private void RaiseButtonPressed()
    {
        WasButtonPressed?.Invoke();
    }
}
