using UnityEngine;

public class RotatableMirror : MonoBehaviour
{
    public float rotateAngle = 45f; // 每次旋轉 45 度

    public void RotateMirror()
    {
        transform.Rotate(0, 0, -rotateAngle);
    }
}
