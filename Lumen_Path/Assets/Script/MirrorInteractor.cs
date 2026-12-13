using UnityEngine;

public class MirrorInteractor : MonoBehaviour
{
    private RotatableMirror currentMirror; // 記錄目前靠近哪一面鏡子

    void Update()
    {
        // 注意：因為你的空白鍵（Jump）已經用來跳躍了，這裡改成按 E 鍵或 F 鍵轉鏡子，才不會邊轉鏡子邊亂跳
        if (currentMirror != null && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.F)))
        {
            currentMirror.RotateMirror();
        }
    }

    // 走進鏡子的 Trigger 感應圈時
    void OnTriggerEnter2D(Collider2D other)
    {
        RotatableMirror mirror = other.GetComponentInParent<RotatableMirror>();
        if (mirror != null)
        {
            currentMirror = mirror;
        }
    }

    // 離開鏡子的 Trigger 感應圈時
    void OnTriggerExit2D(Collider2D other)
    {
        RotatableMirror mirror = other.GetComponentInParent<RotatableMirror>();
        if (mirror != null && mirror == currentMirror)
        {
            currentMirror = null;
        }
    }
}
