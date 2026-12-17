using UnityEngine;

public class Bug : MonoBehaviour
{
    public BugFact fact;
    Vector3 startPos;

    public void Setup(BugFact f)
    {
        fact = f;
        startPos = transform.localPosition;
        transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            if (r.name == "Body") r.material.color = f.colour;
    }

    void Update()
    {
        float hop = Mathf.Abs(Mathf.Sin(Time.time * 4f + startPos.x * 50f)) * 0.004f;
        transform.localPosition = startPos + Vector3.up * hop;
    }

    public void Squash()
    {
        BugHuntGame.Instance.BugSquashed(fact);
        Destroy(gameObject);
    }
}
