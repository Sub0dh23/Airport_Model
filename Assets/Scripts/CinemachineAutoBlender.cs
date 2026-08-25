using UnityEngine;
using System.Collections;

/// <summary>
/// Sequentially activates Cinemachine cameras to create a cinematic walkthrough.
/// Attach to an empty GameObject and assign cameras in the Inspector.
/// </summary>
public class CinemachineAutoBlender : MonoBehaviour
{
    [Tooltip("Cinemachine cameras to blend through sequentially")]
    public GameObject[] cinematicCameras;

    [Tooltip("Duration of each shot in seconds")]
    public float shotDuration = 7f;

    void Start()
    {
        foreach (var cam in cinematicCameras)
        {
            if (cam != null) cam.SetActive(false);
        }

        StartCoroutine(PlaySequence());
    }

    IEnumerator PlaySequence()
    {
        yield return new WaitForSeconds(1f);

        foreach (var cam in cinematicCameras)
        {
            if (cam != null)
            {
                cam.SetActive(true);
                yield return new WaitForSeconds(shotDuration);
            }
        }
    }
}
