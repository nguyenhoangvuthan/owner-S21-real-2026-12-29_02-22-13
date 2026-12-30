using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SevenKeys
{
    [DefaultExecutionOrder(-100)]
    public class GameManager : MonoBehaviour
    {
        public enum Phase { Playing, Puzzle, Wanted, Alarm, Victory }
        public static GameManager Current { get; private set; }
        public PlayerMovement player;
        public Transform checkpoint;
        public GuardAI[] guards;
        public NavMeshSurface surface;
        public TacticalMap map;
        public DragonPuzzle Gems { get; } = new DragonPuzzle();
        public Phase State { get; private set; }
        public bool Online { get; private set; }
        public bool Playing => State == Phase.Playing;
        public bool CanAct => Playing && !map.IsOpen && !player.Hidden;
        public string Message { get; private set; }
        float clearAt;
        ExitGate gate;
        bool leaving;

        void Awake()
        {
            Current = this;
            if (!surface.navMeshData) surface.BuildNavMesh();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            if (Time.time >= clearAt) Message = "";
            var keys = Keyboard.current;
            if (keys == null || leaving) return;
            if (!Playing)
            {
                if (State == Phase.Puzzle)
                {
                    if (keys.escapeKey.wasPressedThisFrame) ClosePuzzle();
                    else if (keys.enterKey.wasPressedThisFrame) Submit();
                }
                else if (keys.rKey.wasPressedThisFrame) Restart();
                return;
            }
            if (!keys.mKey.wasPressedThisFrame) return;
            if (!Online) { Notify("Đồng hồ chưa đồng bộ"); return; }
            player.GetComponent<PlayerInteraction>().Cancel();
            map.Show(!map.IsOpen);
        }

        void SetPhase(Phase phase)
        {
            State = phase;
            map.Show(false);
            player.GetComponent<PlayerInteraction>().Cancel();
            Cursor.lockState = Playing ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !Playing;
            Message = "";
        }

        public void Notify(string text) { Message = text; clearAt = Time.time + 2.4f; }
        public void Sync() { Online = true; Notify("Đã đồng bộ   •   M để xem bản đồ"); }
        public void Caught() { if (Playing && !player.Hidden) SetPhase(Phase.Wanted); }

        public void OpenPuzzle(ExitGate target)
        {
            if (!CanAct || !target.Available) return;
            if (Gems.Collected < DragonPuzzle.Count)
            {
                Notify($"Cần thêm {DragonPuzzle.Count - Gems.Collected} viên ngọc rồng");
                return;
            }
            gate = target;
            SetPhase(Phase.Puzzle);
        }

        public void ClosePuzzle()
        {
            if (State == Phase.Puzzle) SetPhase(Phase.Playing);
        }

        public void Submit()
        {
            if (State != Phase.Puzzle) return;
            if (!Gems.TrySubmit())
            {
                if (Gems.Errors >= DragonPuzzle.MaxErrors)
                {
                    SetPhase(Phase.Alarm);
                    gameObject.AddComponent<AlarmBell>().Ring();
                }
                return;
            }
            gate.Unlock();
            SetPhase(Phase.Playing);
            Notify("Đúng rồi! Đi qua cổng để thoát.");
        }

        public void Finish()
        {
            if (Playing && gate && !gate.Available && Gems.Check()) SetPhase(Phase.Victory);
        }

        public void Restart()
        {
            if (leaving) return;
            leaving = true;
            var scene = gameObject.scene;
#if UNITY_EDITOR
            if (scene.buildIndex < 0)
            {
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path,
                    new LoadSceneParameters(LoadSceneMode.Single));
                return;
            }
#endif
            SceneManager.LoadSceneAsync(scene.buildIndex);
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void OnDestroy()
        {
            if (Current != this) return;
            Current = null;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
