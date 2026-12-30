using UnityEngine;

namespace SevenKeys
{
    public class TacticalMap : MonoBehaviour
    {
        public Camera follow, top;
        public bool IsOpen => top.enabled;
        public void Show(bool open)
        {
            follow.enabled = !open;
            top.enabled = open;
            follow.GetComponent<AudioListener>().enabled = !open;
            top.GetComponent<AudioListener>().enabled = open;
        }

        void LateUpdate()
        {
            if (IsOpen) top.orthographicSize = 24 / Mathf.Min(1, top.aspect);
        }

        Vector2 ScreenPoint(Vector3 world)
        {
            Vector3 p = top.WorldToScreenPoint(world);
            return new Vector2(p.x, Screen.height - p.y);
        }

        void Line(Vector2 a, Vector2 b, float width)
        {
            var old = GUI.matrix;
            GUIUtility.RotateAroundPivot(Vector2.SignedAngle(Vector2.right, b - a), a);
            GUI.DrawTexture(new Rect(a.x, a.y - width / 2, (a - b).magnitude, width), Texture2D.whiteTexture);
            GUI.matrix = old;
        }

        void Marker(Transform actor, Color tint)
        {
            GUI.color = tint;
            var p = ScreenPoint(actor.position);
            GUI.DrawTexture(new Rect(p.x - 5, p.y - 5, 10, 10), Texture2D.whiteTexture);
            Line(p, ScreenPoint(actor.position + actor.forward * 1.2f), 3);
        }

        void OnGUI()
        {
            if (!IsOpen || Event.current.type != EventType.Repaint) return;
            var old = GUI.color;
            var game = GameManager.Current;
            foreach (var guard in game.guards)
            {
                var start = ScreenPoint(guard.eye.position);
                var prev = start;
                for (int i = 0; i <= 36; i++)
                {
                    var edge = ScreenPoint(guard.ViewEdge(guard.angle * (i / 36f - .5f)));
                    GUI.color = new Color(1, .21f, .12f, .8f);
                    Line(prev, edge, 2);
                    GUI.color = new Color(1, .2f, .1f, .22f);
                    Line(start, edge, 2);
                    prev = edge;
                }
                Marker(guard.transform, Color.red);
            }
            Marker(game.player.transform, Color.cyan);
            GUI.color = old;
        }
    }
}
