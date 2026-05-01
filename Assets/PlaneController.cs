using UnityEngine;
using System.Collections;

public class PlaneController : MonoBehaviour
{
    [Header("Paths")]
    public Path landingPath;
    public Path taxiPath;
    public Path pushbackPath;
    public Path taxiOutPath;
    public Path takeoffPath;

    private Transform[] currentPath;
    private int index = 0;

    [Header("Speeds")]
    public float speed = 20f;
    public float landingStartSpeed = 60f;
    public float landingEndSpeed = 20f;
    public float taxiSpeed = 12f;
    public float parkingSpeed = 2f;
    public float slowDownDistance = 10f;

    [Header("Testing Speed Multiplier")]
    public float speedMultiplier = 1f;

    [Header("Pushback")]
    public float pushbackSpeed = 5f;
    public float pushbackTurnSpeed = 120f;

    [Header("Pushback Tug")]
    public GameObject pushbackCarPrefab;
    public Transform pushbackCarSpawnPoint;

    // If car faces wrong direction, adjust Y = 90 / -90 / 180 in Inspector
    public Vector3 pushbackCarRotationOffset = Vector3.zero;

    private GameObject activePushbackCar;
    private Quaternion pushbackCarFixedRotation;

    [Header("Waypoint")]
    public float waypointReachDistance = 1.2f;

    [Header("Service")]
    public bool serviceStarted = false;
    public bool serviceCompleted = false;
    public float serviceDuration = 10f;

    [Header("TaxiOut Settings")]
    public float taxiOutStartWait = 5f;
    public float taxiOutSlowStartDuration = 5f;
    public float taxiOutStartSpeed = 2f;

    [Header("Takeoff Settings")]
    public float takeoffHoldTime = 5f;
    public float takeoffStartSpeed = 15f;
    public float takeoffEndSpeed = 90f;
    public float takeoffAccelerationTime = 8f;
    public float takeoffAlignSpeed = 100f;
    public float takeoffAlignAngle = 2f;

    private float takeoffAccelerationStartTime = 0f;
    private bool takeoffAccelerationStarted = false;

    [Header("Traffic Avoidance")]
    public float trafficCheckDistance = 20f;
    public float trafficCheckRadius = 3f;
    public LayerMask aircraftLayer;

    private bool stoppedForTraffic = false;

    private Stand assignedStand;

    private bool isTaxiOut = false;
    private bool isWaiting = false;
    private bool takeoffHoldDone = false;
    private float taxiOutMoveStartTime = 0f;

    enum PlaneState
    {
        Waiting,
        Landing,
        Taxiing,
        Parked,
        Pushback,
        ReadyForTakeoff,
        Takeoff
    }

    PlaneState state = PlaneState.Waiting;

    // -------------------------
    // SETUP
    // -------------------------

    public void SetLandingPath(Path path)
    {
        landingPath = path;
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
    }

    public void AssignStand(Stand stand)
    {
        assignedStand = stand;
        stand.isOccupied = true;

        taxiPath = stand.taxiPath;
        pushbackPath = stand.pushbackPath;
        taxiOutPath = stand.taxiOutPath;
    }

    // -------------------------
    // UPDATE
    // -------------------------

    void Update()
    {
        if (currentPath == null || currentPath.Length == 0) return;
        if (index >= currentPath.Length) return;
        if (isWaiting) return;

        Transform target = currentPath[index];
        Vector3 dir = (target.position - transform.position).normalized;

        // =========================
        // PUSHBACK - PATH BASED
        // =========================
        if (state == PlaneState.Pushback)
        {
            if (dir != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(-dir);

                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRot,
                    pushbackTurnSpeed * Time.deltaTime
                );
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                target.position,
                pushbackSpeed * speedMultiplier * Time.deltaTime
            );

            // Move tug with plane, but keep tug rotation fixed
            UpdatePushbackCarPosition();
        }

        // =========================
        // TAXI / LANDING / TAKEOFF
        // =========================
        else
        {
            if (dir != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);

                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRot,
                    80f * Time.deltaTime
                );
            }

            float angle = Vector3.Angle(transform.forward, dir);
            float turnFactor = Mathf.Clamp01(1f - angle / 90f);

            float currentSpeed = speed;

            // LANDING
            if (state == PlaneState.Landing)
            {
                float dist = Vector3.Distance(
                    transform.position,
                    currentPath[currentPath.Length - 1].position
                );

                float t = Mathf.Clamp01(dist / 250f);
                t *= t;

                currentSpeed = Mathf.Lerp(
                    landingEndSpeed,
                    landingStartSpeed,
                    t
                );
            }

            // TAXI / TAXIOUT
            else if (state == PlaneState.Taxiing)
            {
                float baseTaxiSpeed = taxiSpeed;

                if (isTaxiOut)
                {
                    float t = Mathf.Clamp01(
                        (Time.time - taxiOutMoveStartTime) / taxiOutSlowStartDuration
                    );

                    baseTaxiSpeed = Mathf.Lerp(
                        taxiOutStartSpeed,
                        taxiSpeed,
                        t
                    );
                }

                currentSpeed = baseTaxiSpeed * turnFactor;

                float dist = Vector3.Distance(
                    transform.position,
                    currentPath[currentPath.Length - 1].position
                );

                if (!isTaxiOut && dist < slowDownDistance)
                {
                    float t = dist / slowDownDistance;
                    t *= t;

                    currentSpeed = Mathf.Lerp(
                        parkingSpeed,
                        taxiSpeed,
                        t
                    );
                }
            }

            // TAKEOFF
            else if (state == PlaneState.Takeoff)
            {
                if (!takeoffAccelerationStarted)
                {
                    currentSpeed = takeoffStartSpeed;
                }
                else
                {
                    float t = Mathf.Clamp01(
                        (Time.time - takeoffAccelerationStartTime) / takeoffAccelerationTime
                    );

                    t = t * t;

                    currentSpeed = Mathf.Lerp(
                        takeoffStartSpeed,
                        takeoffEndSpeed,
                        t
                    );
                }
            }

            // TRAFFIC AVOIDANCE
            if (state == PlaneState.Taxiing && IsPlaneAhead())
            {
                currentSpeed = 0f;

                if (!stoppedForTraffic)
                {
                    Debug.Log(name + " stopped: plane ahead");
                    stoppedForTraffic = true;
                }
            }
            else
            {
                stoppedForTraffic = false;
            }

            // APPLY TEST SPEED MULTIPLIER
            currentSpeed *= speedMultiplier;

            // MOVE FORWARD
            transform.position += transform.forward * currentSpeed * Time.deltaTime;
        }

        // =========================
        // WAYPOINT CHECK
        // =========================
        if (Vector3.Distance(transform.position, target.position) < waypointReachDistance)
        {
            index++;

            if (state == PlaneState.Takeoff && index == 1 && !takeoffHoldDone)
            {
                StartCoroutine(TakeoffHoldRoutine());
                return;
            }

            if (index >= currentPath.Length)
            {
                OnPathComplete();
            }
        }
    }

    // -------------------------
    // PUSHBACK CAR
    // -------------------------

    void SpawnPushbackCar()
    {
        if (pushbackCarPrefab == null)
        {
            Debug.LogWarning("Pushback car prefab missing!");
            return;
        }

        Vector3 spawnPos;
        Quaternion spawnRot;

        if (pushbackCarSpawnPoint != null)
        {
            spawnPos = pushbackCarSpawnPoint.position;
            spawnRot = transform.rotation * Quaternion.Euler(pushbackCarRotationOffset);
        }
        else
        {
            spawnPos = transform.position + transform.forward * 6f;
            spawnRot = transform.rotation * Quaternion.Euler(pushbackCarRotationOffset);
        }

        activePushbackCar = Instantiate(pushbackCarPrefab, spawnPos, spawnRot);

        // Store rotation once
        pushbackCarFixedRotation = spawnRot;

        Debug.Log("Pushback car spawned");
    }

    void UpdatePushbackCarPosition()
    {
        if (activePushbackCar == null) return;

        if (pushbackCarSpawnPoint != null)
        {
            activePushbackCar.transform.position = pushbackCarSpawnPoint.position;
        }
        else
        {
            activePushbackCar.transform.position = transform.position + transform.forward * 6f;
        }

        // Do NOT rotate with path
        activePushbackCar.transform.rotation = pushbackCarFixedRotation;
    }

    void RemovePushbackCar()
    {
        if (activePushbackCar != null)
        {
            Destroy(activePushbackCar);
            activePushbackCar = null;

            Debug.Log("Pushback car removed");
        }
    }

    // -------------------------
    // TAXIOUT WAIT
    // -------------------------

    IEnumerator TaxiOutStartDelay()
    {
        yield return new WaitForSeconds(taxiOutStartWait);

        isWaiting = false;
        taxiOutMoveStartTime = Time.time;

        Debug.Log("TaxiOut started slowly: " + name);
    }

    // -------------------------
    // TAKEOFF HOLD + ALIGNMENT
    // -------------------------

    IEnumerator TakeoffHoldRoutine()
    {
        isWaiting = true;
        takeoffHoldDone = true;

        Debug.Log("Aligning with runway before takeoff: " + name);

        if (index < currentPath.Length)
        {
            Transform runwayTarget = currentPath[index];

            while (true)
            {
                Vector3 dir = runwayTarget.position - transform.position;
                dir.y = 0f;

                if (dir.sqrMagnitude < 0.01f)
                    break;

                Quaternion targetRot = Quaternion.LookRotation(dir.normalized);

                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRot,
                    takeoffAlignSpeed * Time.deltaTime
                );

                float angle = Quaternion.Angle(transform.rotation, targetRot);

                if (angle <= takeoffAlignAngle)
                    break;

                yield return null;
            }
        }

        Debug.Log("Holding before takeoff for " + takeoffHoldTime + " seconds: " + name);

        yield return new WaitForSeconds(takeoffHoldTime);

        takeoffAccelerationStartTime = Time.time;
        takeoffAccelerationStarted = true;

        isWaiting = false;

        Debug.Log("Continuing takeoff with acceleration: " + name);
    }

    // -------------------------
    // STATES
    // -------------------------

    public void StartLanding()
    {
        if (landingPath == null)
        {
            Debug.LogError("LandingPath NULL");
            return;
        }

        state = PlaneState.Landing;
        currentPath = landingPath.waypoints;
        index = 0;
    }

    void StartTaxi()
    {
        if (taxiPath == null)
        {
            Debug.LogError("TaxiPath NULL");
            return;
        }

        state = PlaneState.Taxiing;
        currentPath = taxiPath.waypoints;
        index = 0;
    }

    public void StartPushback()
    {
        if (pushbackPath == null)
        {
            Debug.LogError("Pushback path missing!");
            return;
        }

        state = PlaneState.Pushback;
        currentPath = pushbackPath.waypoints;
        index = 0;

        SpawnPushbackCar();

        Debug.Log("Pushback started: " + name);
    }

    public void StartTaxiOut()
    {
        if (taxiOutPath == null)
        {
            Debug.LogError("TaxiOut path missing!");
            return;
        }

        state = PlaneState.Taxiing;
        currentPath = taxiOutPath.waypoints;
        index = 0;

        isTaxiOut = true;
        isWaiting = true;

        Debug.Log("TaxiOut waiting " + taxiOutStartWait + " seconds: " + name);

        StartCoroutine(TaxiOutStartDelay());
    }

    public void StartTakeoff(Path path)
    {
        if (path == null)
        {
            Debug.LogError("Takeoff path missing!");
            return;
        }

        takeoffPath = path;

        state = PlaneState.Takeoff;
        currentPath = takeoffPath.waypoints;
        index = 0;

        takeoffHoldDone = false;
        takeoffAccelerationStarted = false;
        takeoffAccelerationStartTime = 0f;
        isWaiting = false;

        Debug.Log("Takeoff started: " + name);
    }

    // -------------------------
    // SERVICE
    // -------------------------

    public void StartService()
    {
        if (serviceStarted) return;

        serviceStarted = true;
        Debug.Log("Service started on plane: " + name);

        StartCoroutine(ServiceRoutine());
    }

    IEnumerator ServiceRoutine()
    {
        float t = serviceDuration;

        while (t > 0)
        {
            t -= Time.deltaTime;
            yield return null;
        }

        serviceCompleted = true;
        Debug.Log("Service completed: " + name);

        GameManager.Instance.OnServiceCompleted(this);
    }

    // -------------------------
    // TRAFFIC AVOIDANCE
    // -------------------------

    bool IsPlaneAhead()
    {
        Vector3 origin = transform.position + Vector3.up * 2f + transform.forward * 3f;

        RaycastHit hit;

        if (Physics.SphereCast(
            origin,
            trafficCheckRadius,
            transform.forward,
            out hit,
            trafficCheckDistance,
            aircraftLayer,
            QueryTriggerInteraction.Ignore))
        {
            PlaneController otherPlane = hit.collider.GetComponentInParent<PlaneController>();

            if (otherPlane != null && otherPlane != this)
            {
                return true;
            }
        }

        return false;
    }

    // -------------------------
    // PATH COMPLETE
    // -------------------------

    void OnPathComplete()
    {
        if (state == PlaneState.Landing)
        {
            Debug.Log("Landing complete → Taxi");

            if (assignedStand != null)
            {
                StartTaxi();

                GameManager.Instance.FreeRunway();
                GameManager.Instance.OnPlaneTaxiing(this);
            }
        }

        else if (state == PlaneState.Taxiing && isTaxiOut)
        {
            Debug.Log("Reached runway hold point");

            isTaxiOut = false;
            state = PlaneState.ReadyForTakeoff;

            GameManager.Instance.OnPlaneReadyForTakeoff(this);
        }

        else if (state == PlaneState.Taxiing)
        {
            Debug.Log("Taxi complete → PARKED");

            state = PlaneState.Parked;
            GameManager.Instance.OnPlaneParked(this);
        }

        else if (state == PlaneState.Pushback)
        {
            Debug.Log("Pushback complete");

            if (assignedStand != null)
            {
                assignedStand.isOccupied = false;
            }

            RemovePushbackCar();

            GameManager.Instance.OnPushbackComplete(this);
        }

        else if (state == PlaneState.Takeoff)
        {
            Debug.Log("Plane took off: " + name);

            GameManager.Instance.FreeRunway();

            GameManager.Instance.OnPlaneTakeoffComplete(this);

            Destroy(gameObject);
        }
    }
}