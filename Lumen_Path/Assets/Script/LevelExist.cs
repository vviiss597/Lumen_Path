using UnityEngine;

public class LevelExist : MonoBehaviour
{
    private DoorController doorController;

    void Start()
    {
        doorController = GetComponent<DoorController>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (doorController != null && !doorController.isOpen)
        {
            return;
        }

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))
        {
            Debug.Log("Next level");
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.LoadNextLevel();
            }
            else
            {
                Debug.LogWarning("NO object is detected！");
            }
        }
    }
}
