using UnityEngine;

namespace DreamIsland.Building
{
    /// <summary>Pure math helper for grid snapping. No Unity scene dependency.</summary>
    public static class GridSystem
    {
        public static Vector3 SnapPosition(Vector3 worldPosition, float cellSize)
        {
            if (cellSize <= 0f)
            {
                return worldPosition;
            }

            float x = Mathf.Round(worldPosition.x / cellSize) * cellSize;
            float z = Mathf.Round(worldPosition.z / cellSize) * cellSize;
            return new Vector3(x, worldPosition.y, z);
        }

        public static float SnapRotation(float yawDegrees, float stepDegrees)
        {
            if (stepDegrees <= 0f)
            {
                return yawDegrees;
            }

            return Mathf.Round(yawDegrees / stepDegrees) * stepDegrees;
        }
    }
}
