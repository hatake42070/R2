using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using VContainer;

public class FanController : MonoBehaviour
{
    private BoxCollider2D fanCollider;
    private StageManager stageManager;

    private bool isPressed = false;

    [SerializeField] Animator fanAnimator;
    [SerializeField] Animator windAnimator;
    [SerializeField] WindArea windArea;

    private AudioManager audioManager;

    [SerializeField] private float windForce = 60f;

    private void Awake()
    {
        AnimationReset();
        fanCollider = GetComponent<BoxCollider2D>();
        Debug.Log(fanCollider);
    }

    [Inject]
    public void Construct(AudioManager audioManager)
    {
        this.audioManager = audioManager;
    }

    public void Initialize(StageManager stageManager)
    {
        this.stageManager = stageManager;
    }

    private void AnimationReset()
    {
        windAnimator.SetBool("mouse_up", false);
        windAnimator.SetBool("mouse_down", false);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && stageManager != null && stageManager.CanOperateGimmicks && !IsMouseOverUI())
        {
            Vector2 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            isPressed = fanCollider.OverlapPoint(position);

            if (isPressed)
            {
                Debug.Log("Fan Clicked!");
                if (fanAnimator != null)
                {
                    fanAnimator.SetBool("mouse_up", false);
                    fanAnimator.SetBool("mouse_down", true);
                }
                if(windAnimator != null)
                {
                    windAnimator.SetBool("mouse_down", true);
                    windAnimator.SetBool("mouse_up", false);
                }
                audioManager.PlaySELoop("se_gim_fan");
            }
        }

        if (Input.GetMouseButtonUp(0) && isPressed)
        {
            isPressed = false;
            if (fanAnimator != null)
            {
                fanAnimator.SetBool("mouse_down", false);
                fanAnimator.SetBool("mouse_up", true);
            }
            if(windAnimator != null)
            {
                windAnimator.SetBool("mouse_down", false);
                windAnimator.SetBool("mouse_up", true);
            }
            audioManager.StopSELoop();
        }
    }

    private void FixedUpdate()
    {
        if (!isPressed || stageManager == null || !stageManager.CanOperateGimmicks)
            return;

        Rigidbody2D playerRb = windArea.PlayerRB;
        if (playerRb == null)
            return;

        // x方向だけを考える
        Vector2 direction = playerRb.position - (Vector2)transform.position;
        playerRb.AddForce(direction * windForce, ForceMode2D.Force);
    }

    private bool IsMouseOverUI()
    {
        var eventSystem = EventSystem.current;

#if UNITY_EDITOR
        // なぜかブレークポイントを設置したときリトライが呼ばれない
        return eventSystem != null && eventSystem.IsPointerOverGameObject();
#else
        return eventSystem != null && Input.touchCount > 0 && eventSystem.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
#endif
    }

    //private void OnDisable()
    //{
    //    if (fanAnimator != null)
    //    {
    //        fanAnimator.SetBool("mouse_down", false);
    //        fanAnimator.SetBool("mouse_up", true);
    //    }
    //    if (windAnimator != null)
    //    {
    //        windAnimator.SetBool("mouse_down", false);
    //        windAnimator.SetBool("mouse_up", true);
    //    }
    //    audioManager.StopSELoop();
    //}
}
