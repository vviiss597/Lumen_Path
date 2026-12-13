using UnityEngine;

public enum LightColor
{
    Blue,
    Red,
    Green
}

public class GoalReceiver : MonoBehaviour
{
    public LightColor requiredColor = LightColor.Blue;
    public Sprite inactiveSprite; // 拖入 checkpoint_inactive_0
    public Sprite activeSprite;   // 拖入 checkpoint_active_0

    [HideInInspector]
    public bool isLit = false;

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null && inactiveSprite != null)
            sr.sprite = inactiveSprite;
    }

    public void SetLit(bool isLit)
    {
        this.isLit = isLit;
        if (sr == null) return;
        sr.sprite = isLit ? activeSprite : inactiveSprite;
    }
}
