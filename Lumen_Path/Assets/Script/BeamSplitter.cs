using UnityEngine;

public class BeamSplitter : MonoBehaviour
{
    [Header("for 2 laser beams")]
    public LaserBeam beamA;
    public LaserBeam beamB;

    void Start()
    {
        // close the light in the beginning 
        SetSplitterActive(false, LightColor.Blue);
    }

    // determine laser hit and split the light &and heritage the laser color
    public void SetSplitterActive(bool isActive, LightColor incomingColor)
    {
        if (beamA != null)
        {
            beamA.laserColor = incomingColor;
            beamA.gameObject.SetActive(isActive);
        }

        if (beamB != null)
        {
            beamB.laserColor = incomingColor;
            beamB.gameObject.SetActive(isActive);
        }
    }
}
