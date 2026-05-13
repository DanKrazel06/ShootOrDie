using UnityEngine;

public class CharacterAnimator : MonoBehaviour
{
    public StickmanRenderer stickman;
    public SpriteCharacterRenderer spriteRenderer;

    void Awake()
    {
        if (stickman == null) stickman = GetComponent<StickmanRenderer>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteCharacterRenderer>();
    }

    public void PlayIdle()
    {
        if (spriteRenderer != null) spriteRenderer.PlayIdle();
        else if (stickman != null) stickman.PlayIdle();
    }

    public void PlayAim()
    {
        if (spriteRenderer != null) spriteRenderer.PlayAim();
        else if (stickman != null) stickman.PlayAim();
    }

    public void PlayShoot()
    {
        if (spriteRenderer != null) spriteRenderer.PlayShoot();
        else if (stickman != null) stickman.PlayShoot();
    }

    public void PlayDie()
    {
        if (spriteRenderer != null) spriteRenderer.PlayDie();
        else if (stickman != null) stickman.PlayDie();
    }
}
