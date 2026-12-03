using System.Collections;
using UnityEngine;

// Almost freezes the game for about 0.05 s of real time.
public class HitStop : MonoBehaviour
{
    // Not 0: the project treats timeScale == 0 as "paused" and skips input,
    // so a full stop would swallow a jump or a shot pressed during the freeze.
    const float FrozenScale = 0.02f;

    bool frozen;

    public void Freeze(float seconds)
    {
        if (frozen || Time.timeScale == 0f) // already frozen or paused
            return;

        StartCoroutine(FreezeRoutine(seconds));
    }

    IEnumerator FreezeRoutine(float seconds)
    {
        frozen = true;
        Time.timeScale = FrozenScale;
        yield return new WaitForSecondsRealtime(seconds); // real time ignores timeScale
        Release();
    }

    // Disabled in the middle of a freeze (scene change): never leave the game slow.
    void OnDisable()
    {
        Release();
    }

    void Release()
    {
        // If the player paused during the freeze, timeScale is 0 and belongs to PauseMenu.
        if (frozen && Mathf.Approximately(Time.timeScale, FrozenScale))
            Time.timeScale = 1f;

        frozen = false;
    }
}
