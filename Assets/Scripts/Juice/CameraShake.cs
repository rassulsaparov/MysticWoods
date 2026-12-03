using System.Collections;
using UnityEngine;

// Sits on the Main Camera. The camera never moves in this game, so "home" is constant.
public class CameraShake : MonoBehaviour
{
    Vector3 home;

    void Awake()
    {
        home = transform.localPosition;
    }

    public void Shake(float time, float strength)
    {
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine(time, strength));
    }

    IEnumerator ShakeRoutine(float time, float strength)
    {
        // Scaled time: the shake stops while the game is paused.
        for (float t = 0f; t < time; t += Time.deltaTime)
        {
            if (Time.timeScale > 0f)
            {
                float k = 1f - t / time; // 1 -> 0: the shake decays
                transform.localPosition = home + (Vector3)(Random.insideUnitCircle * strength * k * k);
            }

            yield return null;
        }

        transform.localPosition = home;
    }

    void OnDisable()
    {
        transform.localPosition = home;
    }
}
