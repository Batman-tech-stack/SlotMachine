
using UnityEngine;
using System.Collections;
using System;

public class ReelManager : MonoBehaviour
{
    [Header("Reel References")]
    [SerializeField] private ReelController[] reels;

    [Header("Settings")]
    [SerializeField] private float spinUpTime = 2f;
    [SerializeField] private float stopDelay = 0.5f;

    public IEnumerator PlaySpin(
        SymbolType[] results,
        Action onComplete)
    {
        if (results == null || results.Length != reels.Length)
        {
            Debug.LogError("Invalid reel results!");
            yield break;
        }

        // Start all reels simultaneously
        foreach (ReelController reel in reels)
        {
            reel.StartSpin();
        }

        // Allow all reels to spin together
        yield return new WaitForSeconds(spinUpTime);

        // Stop reels one by one
        for (int i = 0; i < reels.Length; i++)
        {
            yield return StartCoroutine(
                reels[i].StopAtResult(results[i])
            );

            // Delay before stopping the next reel
            if (i < reels.Length - 1)
            {
                yield return new WaitForSeconds(stopDelay);
            }
        }

        // All reels have stopped
        onComplete?.Invoke();
    }
}
