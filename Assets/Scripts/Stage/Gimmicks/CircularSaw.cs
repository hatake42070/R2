using System;
using UnityEngine;
using VContainer;

public class CircularSaw : MonoBehaviour, IStageResultNotice
{
    public event Action<StageResult, Vector2> StageFinished;
    private AudioManager _audioManager;
    private bool isSePlayed;

    [Inject]
    public void Construct(AudioManager audioManager)
    {
        _audioManager = audioManager;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            var direction = (collision.transform.position - transform.position).normalized;
            if (isSePlayed == false)
            {
                isSePlayed = true;
                //_audioManager.PlaySE("marunoko");
            }
            StageFinished?.Invoke(StageResult.GameOver, direction);
        }
    }
}
