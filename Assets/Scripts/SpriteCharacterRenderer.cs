using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteCharacterRenderer : MonoBehaviour
{
    [Header("Sprites par pose")]
    public Sprite idleSprite;
    public Sprite aimSprite;
    public Sprite[] shootSprites;
    public Sprite[] dieSprites;

    [Header("Animation timing")]
    public float shootFrameDuration = 0.08f;
    public float dieFrameDuration = 0.12f;

    [Header("Orientation")]
    public bool facingRight = true;

    SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.flipX = !facingRight;
        PlayIdle();
    }

    public void PlayIdle()
    {
        StopAllCoroutines();
        transform.localEulerAngles = Vector3.zero;
        if (idleSprite != null) sr.sprite = idleSprite;
    }

    public void PlayAim()
    {
        StopAllCoroutines();
        transform.localEulerAngles = Vector3.zero;
        if (aimSprite != null) sr.sprite = aimSprite;
        else if (idleSprite != null) sr.sprite = idleSprite;
    }

    public void PlayShoot()
    {
        StopAllCoroutines();
        StartCoroutine(PlayFrames(shootSprites, shootFrameDuration, false));
    }

    public void PlayDie()
    {
        StopAllCoroutines();
        StartCoroutine(PlayFrames(dieSprites, dieFrameDuration, false));
    }

    IEnumerator PlayFrames(Sprite[] frames, float dur, bool loop)
    {
        if (frames == null || frames.Length == 0) yield break;
        do
        {
            for (int i = 0; i < frames.Length; i++)
            {
                if (frames[i] != null) sr.sprite = frames[i];
                yield return new WaitForSeconds(dur);
            }
        } while (loop);
    }
}
