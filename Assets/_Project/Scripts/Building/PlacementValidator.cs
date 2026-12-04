using UnityEngine;

namespace DreamIsland.Building
{
    /// <summary>
    /// Checks whether a buildable can be placed at a given pose: terrain slope,
    /// collision overlap and (for surface-only decorations) a valid surface normal.
    /// Pure logic against the physics world — holds no placement state itself.
    /// </summary>
    public static class PlacementValidator
    {
        public static bool IsValidPlacement(
            BuildableDefinition definition,
            Vector3 position,
            Quaternion rotation,
            Vector3 boundsHalfExtents,
            LayerMask obstructionMask,
            LayerMask groundMask,
            out string reason)
        {
            if (!TryGetGroundNormal(position, groundMask, out Vector3 groundNormal))
            {
                reason = "No valid ground beneath placement point.";
                return false;
            }

            float slopeAngle = Vector3.Angle(groundNormal, Vector3.up);
            if (slopeAngle > definition.maxSlopeDegrees)
            {
                reason = "Surface is too steep.";
                return false;
            }

            if (definition.surfacePlacementOnly && slopeAngle > 1f)
            {
                reason = "This object requires a flat surface.";
                return false;
            }

            if (Physics.CheckBox(position + Vector3.up * boundsHalfExtents.y, boundsHalfExtents, rotation, obstructionMask))
            {
                reason = "Placement overlaps another object.";
                return false;
            }

            reason = null;
            return true;
        }

        private static bool TryGetGroundNormal(Vector3 position, LayerMask groundMask, out Vector3 normal)
        {
            if (Physics.Raycast(position + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 10f, groundMask))
            {
                normal = hit.normal;
                return true;
            }

            normal = Vector3.up;
            return false;
        }
    }
}
