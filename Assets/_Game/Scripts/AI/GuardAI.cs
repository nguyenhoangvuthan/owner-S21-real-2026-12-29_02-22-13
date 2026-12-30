using UnityEngine;
using UnityEngine.AI;

namespace SevenKeys
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class GuardAI : MonoBehaviour
    {
        public enum State { Patrol, Chase, Search, Return }
        public State Mode { get; private set; }
        public Transform eye;
        public Transform[] points;
        public float patrolSpeed = 2, chaseSpeed = 4.2f, distance = 10, angle = 110;
        public float detectTime = .8f, waitTime = 3, searchTime = 3, catchRange = .8f;
        [Range(0, 90)] public float sweepAngle = 65;
        NavMeshAgent agent;
        Quaternion facing;
        bool scanning;
        float seen, timer;
        int index;
        Vector3 lastSeen;

        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.enabled = true;
            ResetRoute();
        }

        public void ResetRoute()
        {
            if (!agent.Warp(points[0].position))
            {
                Debug.LogError("Check NavMesh at " + points[0].name, this);
                enabled = false;
                return;
            }
            transform.forward = (points[1].position - points[0].position).normalized;
            seen = timer = 0;
            index = 1;
            Move(State.Patrol, points[index].position);
        }

        void Move(State state, Vector3 goal)
        {
            scanning = false;
            agent.updateRotation = true;
            Mode = state;
            agent.speed = state == State.Chase ? chaseSpeed : patrolSpeed;
            agent.SetDestination(goal);
        }

        void LookAround(float elapsed, float duration)
        {
            if (!scanning)
            {
                facing = transform.rotation;
                scanning = true;
                agent.updateRotation = false;
            }
            float phase = Mathf.Clamp01(elapsed / Mathf.Max(.01f, duration));
            float yaw = sweepAngle * Mathf.Sin(phase * 2 * Mathf.PI);
            transform.rotation = Quaternion.Euler(0, yaw, 0) * facing;
        }

        public Vector3 ViewEdge(float degrees)
        {
            var dir = Quaternion.Euler(0, degrees, 0) * transform.forward;
            return Physics.Raycast(eye.position, dir, out var hit, distance, PlayerMovement.Solid,
                QueryTriggerInteraction.Ignore) ? hit.point : eye.position + dir * distance;
        }

        bool Sees(Vector3 target)
        {
            var ray = target - eye.position;
            return ray.sqrMagnitude <= distance * distance
                && Vector3.Angle(transform.forward, Vector3.ProjectOnPlane(ray, Vector3.up)) <= angle / 2
                && !Physics.Linecast(eye.position, target, PlayerMovement.Solid, QueryTriggerInteraction.Ignore);
        }

        void Update()
        {
            var game = GameManager.Current;
            bool paused = !game.Playing;
            if (agent.isStopped != paused) agent.isStopped = paused;
            if (!game.Playing) return;
            var player = game.player;
            bool visible = !player.Hidden && Sees(player.AimPoint);
            seen = visible ? seen + Time.deltaTime : 0;
            if (visible && (Mode == State.Chase || Mode == State.Search || seen >= detectTime))
            {
                timer = 0;
                lastSeen = player.transform.position;
                Move(State.Chase, lastSeen);
                if (Vector3.Distance(transform.position, lastSeen) <= catchRange) game.Caught();
                return;
            }
            if (Mode == State.Chase)
            {
                timer = searchTime;
                Move(State.Search, lastSeen);
            }
            if (Mode == State.Search)
            {
                timer -= Time.deltaTime;
                if (!agent.pathPending && agent.remainingDistance <= .25f)
                    LookAround(searchTime - timer, searchTime);
                if (timer <= 0) Move(State.Return, points[index].position);
                return;
            }
            if (agent.pathPending || agent.remainingDistance > .25f) return;
            Mode = State.Patrol;
            timer += Time.deltaTime;
            LookAround(timer, waitTime);
            if (timer < waitTime) return;
            timer = 0;
            index = (index + 1) % points.Length;
            Move(State.Patrol, points[index].position);
        }
    }
}
