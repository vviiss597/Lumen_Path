using UnityEngine;

public class DoorController : MonoBehaviour
{
    public GoalReceiver[] requiredGoals;
    [Header("For open and close sprite")]
    public Sprite door01Sprite; // open door (door_01)
    public Sprite door08Sprite; // close door(door_08)

    [HideInInspector]
    public bool isOpen = false; // record the door's status

    private SpriteRenderer sr;
    private Collider2D doorCollider;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            if (!col.isTrigger)
            {
                doorCollider = col;
                break;
            }
        }

        if (sr != null && door08Sprite != null)
        {
            sr.sprite = door08Sprite;
        }
    }

    void Update()
    {
        if (requiredGoals == null || requiredGoals.Length == 0) return;

        bool allLit = true;
        foreach (GoalReceiver goal in requiredGoals)
        {
            if (goal != null && !goal.isLit)
            {
                allLit = false;
                break;
            }
        }

        SetDoorOpen(allLit);
    }

    public void SetDoorOpen(bool openState)
    {
        this.isOpen = openState; // update door status

        if (sr != null)
        {
            sr.sprite = isOpen ? door01Sprite : door08Sprite;
        }

        if (doorCollider != null)
        {
            doorCollider.enabled = !isOpen;
        }
    }
}
