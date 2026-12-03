using UnityEngine;

// A shelf above eye level presents its edge/underside to the aiming ray.
// Resolve only the top of that same thin surface, never a surface behind it.
public static class PlacementSurfaceResolver
{
    public static bool TryResolve(RaycastHit aimed, Vector3 eye, float reach, out RaycastHit surface)
    {
        surface = aimed;
        if (aimed.collider == null) return false;
        if (aimed.normal.y >= .25f) return true;
        if (aimed.collider.GetComponentInParent<Openable>() != null ||
            aimed.collider.GetComponentInParent<PickupItem>() != null) return false;
        Vector3 inward = Vector3.ProjectOnPlane(aimed.point - eye, Vector3.up).normalized;
        if (inward.sqrMagnitude < .5f) return false;
        Vector3 probe = aimed.point + inward * .06f + Vector3.up * .25f;
        if (!aimed.collider.Raycast(new Ray(probe, Vector3.down), out var top, .26f) ||
            top.normal.y < .9f || top.point.y < aimed.point.y - .005f ||
            Vector3.Distance(eye, top.point) > reach) return false;
        surface = top;
        return true;
    }
}
