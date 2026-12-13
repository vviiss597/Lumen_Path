using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LaserBeam : MonoBehaviour
{
    [Header("What color is the laser？")]
    public LightColor laserColor = LightColor.Blue;

    public int maxReflections = 10;
    public float maxDistance = 30f;

    private LineRenderer lineRenderer;
    private GoalReceiver lastHitGoal;
    private BeamSplitter lastHitSplitter; // 新增：記錄上一瞬間照到的分光器

    void Awake() // 改成 Awake，確保分光器一開啟子物件時就能立刻抓到 LineRenderer
    {
        lineRenderer = GetComponent<LineRenderer>();
        Physics2D.queriesStartInColliders = false;
    }

    void Update()
    {
        CastLaser();
    }

    // 新增：當這道雷射被關閉時（例如主雷射移開分光器），自動把照亮的石碑或下一個分光器關掉
    void OnDisable()
    {
        if (lastHitGoal != null)
        {
            lastHitGoal.SetLit(false);
            lastHitGoal = null;
        }
        if (lastHitSplitter != null)
        {
            lastHitSplitter.SetSplitterActive(false, laserColor);
            lastHitSplitter = null;
        }
    }

    void CastLaser()
    {
        Vector2 currentPos = transform.position;
        Vector2 currentDir = transform.right;

        lineRenderer.positionCount = 1;
        lineRenderer.SetPosition(0, currentPos);

        GoalReceiver currentHitGoal = null;
        BeamSplitter currentHitSplitter = null; // 新增：記錄目前這一瞬間照到的分光器

        for (int i = 0; i < maxReflections; i++)
        {
            RaycastHit2D hit = Physics2D.Raycast(currentPos, currentDir, maxDistance);

            if (hit.collider != null)
            {
                lineRenderer.positionCount += 1;
                lineRenderer.SetPosition(lineRenderer.positionCount - 1, hit.point);

                if (hit.collider.CompareTag("Mirror") && Vector2.Dot(currentDir, hit.collider.transform.right) < -0.1f)
                {
                    currentDir = Vector2.Reflect(currentDir, hit.normal);
                    currentPos = hit.point + currentDir * 0.01f;
                }
                else if (hit.collider.CompareTag("Splitter")) // 新增：偵測到分光器
                {
                    currentHitSplitter = hit.collider.GetComponent<BeamSplitter>();
                    break;
                }
                else if (hit.collider.CompareTag("goal"))
                {
                    GoalReceiver hitGoal = hit.collider.GetComponent<GoalReceiver>();
                    // color matching --> record the goal
                    if (hitGoal != null && hitGoal.requiredColor == laserColor)
                    {
                        currentHitGoal = hitGoal;
                    }
                    break;
                }
                else
                {
                    break;
                }
            }
            else
            {
                lineRenderer.positionCount += 1;
                lineRenderer.SetPosition(lineRenderer.positionCount - 1, currentPos + currentDir * maxDistance);
                break;
            }
        }

        // if light is not hitting --> close the door again
        if (lastHitGoal != null && lastHitGoal != currentHitGoal)
        {
            lastHitGoal.SetLit(false);
        }

        // light up current goal
        if (currentHitGoal != null)
        {
            currentHitGoal.SetLit(true);
        }

        lastHitGoal = currentHitGoal;

        // 新增：更新分光器狀態（移開就關掉、照到就開啟）
        if (lastHitSplitter != null && lastHitSplitter != currentHitSplitter)
        {
            lastHitSplitter.SetSplitterActive(false, laserColor);
        }

        if (currentHitSplitter != null)
        {
            currentHitSplitter.SetSplitterActive(true, laserColor);
        }

        lastHitSplitter = currentHitSplitter;
    }
}
