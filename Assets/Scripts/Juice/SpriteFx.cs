using System.Collections;
using UnityEngine;

// Drives the two properties of the SpriteJuice Shader Graph on one sprite:
// _FlashAmount (0 = normal, 1 = white) and _Dissolve (0 = whole, 1 = gone).
// A MaterialPropertyBlock keeps one shared material, so a hit never creates a new one.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFx : MonoBehaviour
{
    const float FlashTime = 0.08f;
    const float FadeTime = 0.05f;
    const float DissolveTime = 0.6f;

    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");
    static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

    SpriteRenderer sprite;
    MaterialPropertyBlock block;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        StopAllCoroutines();
        Set(DissolveId, 0f);
        StartCoroutine(FlashRoutine());
    }

    public void Dissolve()
    {
        StopAllCoroutines();
        StartCoroutine(DissolveRoutine(false));
    }

    public void Clear()
    {
        StopAllCoroutines();
        Set(FlashId, 0f);
        Set(DissolveId, 0f);
    }

    // The dead enemy is destroyed at once. This copy has no collider and no AI: it only burns away.
    public void LeaveDissolvingCopy()
    {
        GameObject copy = new GameObject(name + "_Dissolve");
        copy.transform.SetPositionAndRotation(transform.position, transform.rotation);
        copy.transform.localScale = transform.lossyScale;

        SpriteRenderer visual = copy.AddComponent<SpriteRenderer>();
        visual.sprite = sprite.sprite;
        visual.sharedMaterial = sprite.sharedMaterial;
        visual.color = sprite.color;
        visual.flipX = sprite.flipX;
        visual.sortingLayerID = sprite.sortingLayerID;
        visual.sortingOrder = sprite.sortingOrder;

        SpriteFx fx = copy.AddComponent<SpriteFx>();
        fx.StartCoroutine(fx.DissolveRoutine(true));
    }

    IEnumerator FlashRoutine()
    {
        Set(FlashId, 1f);
        // Scaled time: the white frame holds longer during hit stop.
        yield return new WaitForSeconds(FlashTime);

        for (float t = 0f; t < FadeTime; t += Time.deltaTime)
        {
            Set(FlashId, 1f - t / FadeTime);
            yield return null;
        }

        Set(FlashId, 0f);
    }

    IEnumerator DissolveRoutine(bool destroyAfter)
    {
        yield return FlashRoutine();

        for (float t = 0f; t < DissolveTime; t += Time.deltaTime)
        {
            Set(DissolveId, t / DissolveTime);
            yield return null;
        }

        Set(DissolveId, 1f);
        if (destroyAfter)
            Destroy(gameObject);
    }

    void Set(int property, float value)
    {
        sprite.GetPropertyBlock(block);
        block.SetFloat(property, value);
        sprite.SetPropertyBlock(block);
    }
}
