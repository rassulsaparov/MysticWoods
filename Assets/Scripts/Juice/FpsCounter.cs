using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class FpsCounter : MonoBehaviour
{
    Text label;
    float timer;
    int frames;

    // Phones run at 30 FPS unless the game asks for more.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void UnlockFrameRate()
    {
        Application.targetFrameRate = 60;
    }

    void Awake()
    {
        label = GetComponent<Text>();
    }

    void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime; // real time: right during hit stop
        if (timer < 0.5f)
            return;

        label.text = Mathf.RoundToInt(frames / timer) + " FPS";
        frames = 0;
        timer = 0f;
    }
}
