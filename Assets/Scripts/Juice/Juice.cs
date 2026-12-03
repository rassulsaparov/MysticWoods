using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// One entry point for all game-feel effects. Gameplay scripts report an event
// (Juice.PlayerHurt, Juice.Pickup...) and this class decides which effects it gets.
// Big events get big effects, small events get only particles.
// Without a JuiceSystem in the scene, or with effects switched off, every call does nothing.
public class Juice : MonoBehaviour
{
    public static Juice Instance { get; private set; }

    [Header("Particle prefabs (Looping off, Stop Action: Destroy)")]
    [SerializeField] ParticleSystem hitFx;
    [SerializeField] ParticleSystem deathFx;
    [SerializeField] ParticleSystem hurtFx;
    [SerializeField] ParticleSystem pickupFx;
    [SerializeField] ParticleSystem dustFx;
    [SerializeField] ParticleSystem winFx;

    [Header("Shader Graph material: hit flash and dissolve")]
    [SerializeField] Material spriteMaterial;

    [Header("Camera and time")]
    [SerializeField] CameraShake shake;
    [SerializeField] HitStop hitStop;

    const float OverlayFadeTime = 0.7f;

    static bool Active => Instance != null && JuiceSwitch.On;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // Gives a character the Shader Graph material. With both values at 0 it looks like the normal sprite.
    public static void Prepare(GameObject character)
    {
        if (Instance == null || Instance.spriteMaterial == null || character == null)
            return;

        // The boss draws through a child object, so take the renderer that is really visible.
        foreach (SpriteRenderer visual in character.GetComponentsInChildren<SpriteRenderer>())
        {
            if (!visual.enabled)
                continue;

            visual.sharedMaterial = Instance.spriteMaterial;
            if (visual.GetComponent<SpriteFx>() == null)
                visual.gameObject.AddComponent<SpriteFx>();
            return;
        }
    }

    // ------------------------------------------------------------ events

    // An enemy survives the hit (the boss).
    public static void EnemyHit(GameObject enemy)
    {
        if (!Active)
            return;

        Spawn(Instance.hitFx, enemy.transform.position);
        SpriteFx fx = enemy.GetComponentInChildren<SpriteFx>();
        if (fx != null)
            fx.Flash();

        Instance.shake.Shake(0.12f, 0.05f);
    }

    // Call before the enemy object is disabled: the dissolve plays on a copy of its sprite,
    // so the enemy itself stops hurting the player at once.
    public static void EnemyDeath(GameObject enemy, bool isBoss)
    {
        if (!Active)
            return;

        Spawn(Instance.hitFx, enemy.transform.position);
        Spawn(Instance.deathFx, enemy.transform.position);
        SpriteFx fx = enemy.GetComponentInChildren<SpriteFx>();
        if (fx != null)
            fx.LeaveDissolvingCopy();

        Instance.shake.Shake(isBoss ? 0.35f : 0.18f, isBoss ? 0.2f : 0.09f);
        Instance.hitStop.Freeze(isBoss ? 0.08f : 0.05f);
    }

    public static void PlayerHurt(GameObject player, bool fatal)
    {
        if (!Active)
            return;

        Spawn(Instance.hurtFx, player.transform.position);
        SpriteFx fx = player.GetComponentInChildren<SpriteFx>();
        if (fx != null && !fatal)
            fx.Flash();

        Instance.shake.Shake(0.22f, 0.15f);
        Instance.hitStop.Freeze(0.05f);
    }

    // Game over: the player burns away. ResetSprite brings the player back for the retry.
    public static void PlayerDeath(GameObject player)
    {
        if (!Active)
            return;

        Spawn(Instance.deathFx, player.transform.position);
        SpriteFx fx = player.GetComponentInChildren<SpriteFx>();
        if (fx != null)
            fx.Dissolve();
    }

    public static void ResetSprite(GameObject character)
    {
        SpriteFx fx = character.GetComponentInChildren<SpriteFx>();
        if (fx != null)
            fx.Clear();
    }

    public static void Pickup(Vector3 position)
    {
        if (Active)
            Spawn(Instance.pickupFx, position);
    }

    // Jump and landing dust under the feet.
    public static void Dust(Vector3 feet)
    {
        if (Active)
            Spawn(Instance.dustFx, feet);
    }

    // One burst at the exit and one in the middle of the screen, because the next level loads at once.
    public static void Win(Vector3 position)
    {
        if (!Active)
            return;

        Spawn(Instance.winFx, position);
        Spawn(Instance.winFx, new Vector3(0f, 0.5f, 0f));
    }

    // The end panel fades in, so the last effect stays visible behind it. Its buttons work at once.
    public static void FadeIn(Image overlay)
    {
        if (Active)
            Instance.StartCoroutine(Instance.FadeRoutine(overlay));
    }

    // ------------------------------------------------------------ helpers

    static void Spawn(ParticleSystem prefab, Vector3 position)
    {
        // Play On Awake starts the burst, Stop Action: Destroy removes the object.
        if (prefab != null)
            Instantiate(prefab, new Vector3(position.x, position.y, 0f), prefab.transform.rotation);
    }

    IEnumerator FadeRoutine(Image overlay)
    {
        Color color = overlay.color;
        float target = color.a;
        for (float t = 0f; t < OverlayFadeTime; t += Time.unscaledDeltaTime)
        {
            // The player can press RETRY during the fade, which destroys the panel.
            if (overlay == null)
                yield break;

            color.a = target * t / OverlayFadeTime;
            overlay.color = color;
            yield return null;
        }

        if (overlay != null)
        {
            color.a = target;
            overlay.color = color;
        }
    }
}
