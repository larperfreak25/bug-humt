using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TapInput : MonoBehaviour
{
    void Update()
    {
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;
        Vector2 screenPos = Pointer.current.position.ReadValue();

        if (TappedOnUI(screenPos)) return;
        if (!BugHuntGame.Instance.CanSquash) return;

        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        if (Physics.SphereCast(ray, 0.005f, out RaycastHit hit, 5f))
        {
            Bug bug = hit.collider.GetComponentInParent<Bug>();
            if (bug != null) bug.Squash();
        }
    }

    bool TappedOnUI(Vector2 screenPos)
    {
        PointerEventData data = new PointerEventData(EventSystem.current) { position = screenPos };
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);
        return results.Count > 0;
    }
}
