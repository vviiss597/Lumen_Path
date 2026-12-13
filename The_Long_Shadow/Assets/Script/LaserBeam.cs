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

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    void Update()
    {
        CastLaser();
    }

    void CastLaser()
    {
        Vector2 currentPos = transform.position;
        Vector2 currentDir = transform.right;

        lineRenderer.positionCount = 1;
        lineRenderer.SetPosition(0, currentPos);

        GoalReceiver currentHitGoal = null;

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
    }
}
