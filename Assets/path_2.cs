using UnityEngine;

public class path_2 : MonoBehaviour
{
    public Path landingPath;
    public Path taxiPath;

    private Transform[] currentPath;
    private int index = 0;

    [Header("Speeds")]
    public float speed = 20f;              // base speed
    public float landingStartSpeed = 60f;  // fast touchdown
    public float landingEndSpeed = 20f;    // slow near exit
    public float taxiSpeed = 12f;          // taxi speed
                                           // public float taxiSpeed = 5f;
    public float parkingSpeed = 2f;
    public float slowDownDistance = 10f;

    enum PlaneState { Incoming, Landing, Taxiing, Parked }
    PlaneState state = PlaneState.Incoming;

    void Start()
    {
        StartLanding();
    }

    /*void Update()
    {
        if (currentPath == null || currentPath.Length == 0) return;
        if (index >= currentPath.Length) return;

        // 🔥 LOOK-AHEAD TARGETa
        int lookAheadIndex = Mathf.Min(index + 3, currentPath.Length - 1);
        Transform lookTarget = currentPath[lookAheadIndex];

        // 👉 Direction
        Vector3 dir = (lookTarget.position - transform.position).normalized;
        if (dir.magnitude < 0.01f) return;

        // ✅ ROTATION (STRONG & STABLE)
        float rotationSpeed = 120f;

        Quaternion targetRotation = Quaternion.LookRotation(dir);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );

        // 🎯 TURN-BASED SPEED REDUCTION
        float angle = Vector3.Angle(transform.forward, dir);
        float turnFactor = Mathf.InverseLerp(0f, 90f, angle); // 0 → 1
        float turnSpeed = Mathf.Lerp(speed, 3f, turnFactor);

        float currentSpeed = turnSpeed;

        // ✈️ LANDING SPEED CONTROL
        if (state == PlaneState.Landing)
        {
            Transform finalTarget = currentPath[currentPath.Length - 1];

            float distToEnd = Vector3.Distance(transform.position, finalTarget.position);
            float totalDist = Vector3.Distance(currentPath[0].position, finalTarget.position);

            float t = Mathf.Clamp01(distToEnd / totalDist);
            t = t * t; // smooth braking

            currentSpeed = Mathf.Lerp(landingEndSpeed, landingStartSpeed, t);
        }

        // 🚕 TAXI SPEED CONTROL
        if (state == PlaneState.Taxiing)
        {
            currentSpeed = Mathf.Lerp(3f, taxiSpeed, 1f - turnFactor);
        }

        // 🚀 MOVE TOWARDS CURRENT WAYPOINT (NOT LOOKAHEAD)
        Transform currentTarget = currentPath[index];

        transform.position = Vector3.MoveTowards(
            transform.position,
            currentTarget.position,
            currentSpeed * Time.deltaTime
        );

        // ✅ WAYPOINT CHECK
        if (Vector3.Distance(transform.position, currentTarget.position) < 1.2f)
        {
            index++;

            if (index >= currentPath.Length)
            {
                OnPathComplete();
            }
        }
    } */
    void Update()
    {
        if (currentPath == null || currentPath.Length == 0) return;
        if (index >= currentPath.Length) return;

        Transform target = currentPath[index];

        // 👉 Direction towards target
        Vector3 dir = (target.position - transform.position).normalized;

        // 👉 Angle for turn detection
        float angle = Vector3.Angle(transform.forward, dir);

        // 👉 ROTATION
        float rotationSpeed = 60f;
        Quaternion targetRotation = Quaternion.LookRotation(dir);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );

        // 🛑 STOP IF SHARP TURN (mostly for taxi)
        float turnThreshold = 20f;
        if (angle > turnThreshold && state != PlaneState.Landing)
        {
            return;
        }

        // 🚀 SPEED CONTROL
        float currentSpeed = speed;

        // ✈️ LANDING SLOWDOWN (main feature)
        if (state == PlaneState.Landing)
        {
            Transform finalTarget = currentPath[currentPath.Length - 1];

            float distToEnd = Vector3.Distance(transform.position, finalTarget.position);
            float totalDist = Vector3.Distance(currentPath[0].position, finalTarget.position);

            float t = distToEnd / totalDist; // 1 → 0
            t = t * t; // smooth braking curve

            currentSpeed = Mathf.Lerp(landingEndSpeed, landingStartSpeed, t);
        }

        // 🚕 (Optional) Taxi slow near stand — keep if you want both effects
        if (state == PlaneState.Taxiing)
        {
            Transform finalTarget = currentPath[currentPath.Length - 1];
            float distToEnd = Vector3.Distance(transform.position, finalTarget.position);

            if (distToEnd < slowDownDistance)
            {
                float t = distToEnd / slowDownDistance;
                t = t * t;

                currentSpeed = Mathf.Lerp(parkingSpeed, speed, t);
            }
        }

        // 👉 MOVE
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            currentSpeed * Time.deltaTime
        );

        // ✅ WAYPOINT CHECK
        if (Vector3.Distance(transform.position, target.position) < 0.3f)
        {
            index++;

            if (index >= currentPath.Length)
            {
                OnPathComplete();
            }
        }
    }

    void StartLanding()
    {
        state = PlaneState.Landing;
        currentPath = landingPath.waypoints;
        index = 0;
    }

    void StartTaxi()
    {
        state = PlaneState.Taxiing;
        currentPath = taxiPath.waypoints;
        index = 0;
    }

    void OnPathComplete()
    {
        if (state == PlaneState.Landing)
        {
            StartTaxi();
        }
        else if (state == PlaneState.Taxiing)
        {
            state = PlaneState.Parked;
            Debug.Log("Plane parked at stand");
        }
    }
}