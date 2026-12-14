using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Button押下時にボタンを有効化/無効化し，それに応じて色を変更するクラス
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonInteractability : MonoBehaviour
{
    private Button _button;
    [SerializeField] private Color _enableColor = new Color32(255, 255, 255, 255);
    [SerializeField] private Color _disableColor = new Color32(150, 150, 150, 255);

    private void Start()
    {
        _button = GetComponent<Button>();
    }

    /// <summary>
    /// ボタンを有効・無効化し，色を調整する
    /// </summary>
    /// <param name="isIntaractable">ボタンの有効状態</param>
    public void SetIntaractable(bool isIntaractable)
    {
        // ボタンを有効/無効にする
        _button.interactable = isIntaractable;

        // 有効/無効 状態によって色を変更
        if (isIntaractable)
        {
            _button.image.color = _enableColor;
        }
        else
        {
            _button.image.color = _disableColor;
        }
    }
}
