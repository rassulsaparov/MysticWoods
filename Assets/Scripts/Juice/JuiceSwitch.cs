using UnityEngine;
using UnityEngine.Rendering;

// Turns every effect off and on for the before/after video: the small FX button in the HUD.
public class JuiceSwitch : MonoBehaviour
{
    public static bool On { get; private set; } = true;

    [SerializeField] Volume postVolume; // the Global Volume of the scene

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSwitch()
    {
        On = true;
    }

    void Awake()
    {
        // The choice survives Restart, so both halves of the video can start from the same moment.
        postVolume.enabled = On;
    }

    public void Toggle()
    {
        On = !On;
        postVolume.enabled = On;
    }
}
