using UnityEngine;

namespace Slot.Game
{
    public static class GameMath
    {
        public static Vector3 Parabola(Vector3 start, Vector3 end, float height, float t)
        {
            var mid = Vector3.Lerp(start, end, t);
            return new Vector3(mid.x, 4 * (-height * t * t + height * t) + Mathf.Lerp(start.y, end.y, t), mid.z);
        }

        public static Vector2 Parabola(Vector2 start, Vector2 end, float height, float t)
        {
            var mid = Vector2.Lerp(start, end, t);
            return new Vector2(mid.x, 4 * (-height * t * t + height * t) + Mathf.Lerp(start.y, end.y, t));
        }
    }
}