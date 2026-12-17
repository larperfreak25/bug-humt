using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PageContent : MonoBehaviour
{
    public Bug bugPrefab;
    public Vector2 pageSize = new Vector2(0.20f, 0.2318f); // page size in meters

    ARTrackedImage image;
    bool tracking;
    bool spawned;

    void Update()
    {
        if (image == null) image = GetComponent<ARTrackedImage>();
        bool nowTracking = image != null && image.trackingState == TrackingState.Tracking;

        if (nowTracking != tracking)
        {
            tracking = nowTracking;
            BugHuntGame.Instance.PageFound(tracking);
            foreach (Transform child in transform) child.gameObject.SetActive(tracking);
        }

        if (tracking && !spawned && BugHuntGame.Instance.Started) SpawnBugs();
    }

    public void SpawnBugs()
    {
        foreach (Transform child in transform) Destroy(child.gameObject);
        spawned = true;

        Vector2 size = pageSize;
        if (image != null && image.size.x > 0.01f) size = image.size;

        foreach (BugFact fact in BugHuntGame.Instance.facts)
        {
            Bug bug = Instantiate(bugPrefab, transform);
            bug.transform.localPosition = new Vector3((fact.spot.x - 0.5f) * size.x, 0.006f, (0.5f - fact.spot.y) * size.y);
            bug.Setup(fact);
            bug.gameObject.SetActive(tracking);
        }
    }
}
