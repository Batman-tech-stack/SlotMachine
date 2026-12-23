
using UnityEngine;
using System.Collections;
using System;

public class ReelManager : MonoBehaviour
{
    [Header("Reel References")]
    [SerializeField] private ReelController[] reels;

    [Header("Settings")]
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

        for (int i = 0; i < reels.Length; i++)
        {
            yield return StartCoroutine(
                reels[i].Spin(results[i])
            );

            if (i < reels.Length - 1)
                yield return new WaitForSeconds(stopDelay);
        }

        onComplete?.Invoke();
    }
}
