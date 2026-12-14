using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public static class Pausable
{
    public static UniTask WaitWhilePaused(GameFlowData gameFlow, CancellationToken cancellationToken = default)
    {
        return UniTask.WaitWhile(() => gameFlow.IsPlaying == false, PlayerLoopTiming.Update, cancellationToken);
    }

    public static async UniTask Delay(TimeSpan delay, GameFlowData gameFlow, CancellationToken cancellationToken = default)
    {
        float remaining = (float)delay.TotalSeconds;

        while (remaining > 0f)
        {
            await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);

            if (gameFlow.IsPlaying)
            {
                remaining -= Time.deltaTime;
            }
        }
    }
}
