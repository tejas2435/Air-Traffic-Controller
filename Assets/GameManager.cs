using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public Transform flightListParent;
    public GameObject flightButtonPrefab;

    [Header("Plane")]
    public GameObject planePrefab;
    public Transform spawnPoint;
    public Path landingPath;
    public Path takeoffPath;

    [Header("Flight Limit")]
    public int maxUpcomingFlights = 10;

    [Header("Stand / Runway")]
    public Stand selectedStand;
    public bool runwayBusy = false;

    [Header("Flight Spawn")]
    public float spawnInterval = 10f;
    private float timer = 0f;
    private int flightCounter = 1;

    [Header("Service UI")]
    public GameObject serviceButtonPrefab;
    public Transform serviceListParent;

    public List<FlightData> upcomingFlights = new List<FlightData>();
    public FlightData selectedFlight;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        UpdateFlightTimers();

        if (runwayBusy) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnFlight();
            timer = 0f;
        }
    }

    public void FreeRunway()
    {
        runwayBusy = false;
        Debug.Log("Runway FREE");
    }

    
    void SpawnFlight()
    {
        if (upcomingFlights.Count >= maxUpcomingFlights)
        {
            Debug.Log("Maximum upcoming flights reached");
            return;
        }


        string id = "F" + flightCounter.ToString("000");

        FlightData newFlight = new FlightData
        {
            flightID = id,
            remainingTime = 25f,
            isHandled = false,
            isDelayed = false,
            state = FlightState.Incoming 
        };

        upcomingFlights.Add(newFlight);

        GameObject btnObj = Instantiate(flightButtonPrefab, flightListParent);

        TMP_Text btnText = btnObj.GetComponentInChildren<TMP_Text>();
        btnText.text = id;

        newFlight.buttonText = btnText;
        newFlight.buttonObj = btnObj;

        Button btn = btnObj.GetComponent<Button>();

        btn.onClick.AddListener(() =>
        {
            SelectFlight(newFlight, btn);
        });

        flightCounter++;

        Debug.Log("New Flight Arrived: " + id);
    }

    
    void UpdateFlightTimers()
    {
        for (int i = upcomingFlights.Count - 1; i >= 0; i--)
        {
            var flight = upcomingFlights[i];

            
            if (flight.state != FlightState.Incoming)
                continue;

            flight.remainingTime -= Time.deltaTime;

            if (flight.buttonText)
            {
                if (flight.isDelayed)
                {
                    flight.buttonText.text = flight.flightID + " (DELAYED)";
                }
                else
                {
                    int time = Mathf.CeilToInt(flight.remainingTime);
                    flight.buttonText.text = flight.flightID + " (" + time + "s)";
                }
            }

            if (flight.remainingTime <= 0 && !flight.isDelayed)
            {
                flight.isDelayed = true;

                Debug.Log("Flight DELAYED: " + flight.flightID);

                if (flight.buttonObj)
                {
                    var img = flight.buttonObj.GetComponentInChildren<Image>();
                    if (img) img.color = Color.red;
                }
            }
        }
    }

    
    public void SelectStand(Stand stand)
    {
        if (stand == null || stand.isOccupied)
        {
            Debug.Log("Stand not available");
            return;
        }

        selectedStand = stand;
        Debug.Log("Selected Stand: " + stand.standName);
    }

    
    public void SelectFlight(FlightData flight, Button btn)
    {
        selectedFlight = flight;
        Debug.Log("Selected Flight: " + flight.flightID);
    }

    
    public void OnLandButton()
    {
        if (selectedFlight == null)
        {
            Debug.Log("No flight selected");
            return;
        }

        if (selectedFlight.state != FlightState.Incoming)
        {
            Debug.Log("Flight not in Incoming state");
            return;
        }

        if (selectedStand == null)
        {
            Debug.Log("No stand selected");
            return;
        }

        if (runwayBusy)
        {
            Debug.Log("Runway busy");
            return;
        }

        FlightData flight = selectedFlight;
        Stand stand = selectedStand;

        runwayBusy = true;

        GameObject planeObj = Instantiate(planePrefab, spawnPoint.position, spawnPoint.rotation);

        PlaneController controller = planeObj.GetComponent<PlaneController>();

        if (controller != null)
        {
            controller.SetLandingPath(landingPath);
            controller.AssignStand(stand);
            controller.StartLanding();

            
            flight.plane = controller;

           
            flight.state = FlightState.Landing;
        }

        if (flight.buttonText)
        {
            flight.buttonText.text = flight.flightID + " (Landing)";
        }

        selectedFlight = null;
        selectedStand = null;
    }

 

    public void OnPlaneTaxiing(PlaneController plane)
    {
        FlightData flight = FindFlight(plane);

        if (flight != null)
        {
            flight.state = FlightState.Taxiing;

            if (flight.buttonText)
                flight.buttonText.text = flight.flightID + " (Taxiing)";
        }
    }

    public void CreateServiceRequest(FlightData flight)
    {
        GameObject btnObj = Instantiate(serviceButtonPrefab, serviceListParent);

        Button btn = btnObj.GetComponent<Button>();

        flight.serviceButtonObj = btnObj;

       
        btn.onClick.AddListener(() =>
        {
            StartService(flight);
        });

        
        StartCoroutine(ServiceCountdown(flight, 25f));
    }

    IEnumerator ServiceCountdown(FlightData flight, float time)
    {
        float t = time;

        while (t > 0 && flight.state == FlightState.Parked)
        {
            t -= Time.deltaTime;

            if (flight.buttonText != null)
            {
                flight.buttonText.text =
                    flight.flightID + " Waiting Service (" + Mathf.CeilToInt(t) + "s)";
            }

            yield return null;
        }

       
        if (flight.state == FlightState.Parked)
        {
            if (flight.buttonText != null)
                flight.buttonText.text = flight.flightID + " SERVICE DELAYED";

            Debug.Log("Service delayed: " + flight.flightID);
        }
    }

    void StartService(FlightData flight)
    {
        if (flight.plane == null) return;

        flight.state = FlightState.Servicing;

        flight.plane.StartService();

       
        if (flight.serviceButtonObj != null)
            Destroy(flight.serviceButtonObj);

        
        if (flight.buttonText != null)
            flight.buttonText.text = flight.flightID + " (Servicing)";
    }

    public void OnPlaneParked(PlaneController plane)
    {
        FlightData flight = FindFlight(plane);

        if (flight != null)
        {
            flight.state = FlightState.Parked;

            if (flight.buttonText != null)
                flight.buttonText.text = flight.flightID + " (Parked)";

            
            StartCoroutine(ServiceDelay(flight, 5f));

        }
    }
    IEnumerator ServiceDelay(FlightData flight, float delay)
    {
        yield return new WaitForSeconds(delay);

       
        if (flight.state == FlightState.Parked)
        {
            CreateServiceRequest(flight);
        }
    }



    public void OnServiceCompleted(PlaneController plane)
    {
        FlightData flight = FindFlight(plane);

        if (flight != null)
        {
            flight.state = FlightState.ServiceCompleted;

            if (flight.buttonText != null)
                flight.buttonText.text = flight.flightID + " (Service Done)";
        }
    }

    FlightData FindFlight(PlaneController plane)
    {
        foreach (var f in upcomingFlights)
        {
            if (f.plane == plane)
                return f;
        }
        return null;
    }

    void HandleTakeoffLogic()
    {
        foreach (var plane in readyPlanes)
        {
            if (plane == null) continue;

            // 🚫 if runway busy → wait
            if (runwayBusy)
                return;

            // 🚫 check plane ahead
            if (IsPlaneAhead(plane))
                continue;

            // ✅ CLEAR → TAKEOFF
            runwayBusy = true;

            plane.StartTakeoff(takeoffPath);

            readyPlanes.Remove(plane);
            break; // only one takeoff at a time
        }
    }

    public void OnPushbackButton()
    {
        if (selectedFlight == null)
        {
            Debug.Log("No flight selected");
            return;
        }

        if (selectedFlight.state != FlightState.ServiceCompleted)
        {
            Debug.Log("Service not completed");
            return;
        }

        if (selectedFlight.plane == null)
        {
            Debug.Log("Plane not assigned");
            return;
        }

        // ✅ update state
        selectedFlight.state = FlightState.Pushback;

        // ✅ start pushback on plane
        selectedFlight.plane.StartPushback();

        // ✅ update UI
        if (selectedFlight.buttonText != null)
        {
            selectedFlight.buttonText.text =
                selectedFlight.flightID + " (Pushback)";
        }

        Debug.Log("Pushback started for: " + selectedFlight.flightID);
    }

    public void OnPushbackComplete(PlaneController plane)
    {
        FlightData flight = FindFlight(plane);

        if (flight != null)
        {
            flight.state = FlightState.TaxiOut;

            if (flight.buttonText != null)
                flight.buttonText.text = flight.flightID + " (TaxiOut)";

            plane.StartTaxiOut(); // ✅ SIMPLE
        }
    }

    bool IsPlaneAhead(PlaneController current)
    {
        float checkDistance = 15f; // tweak this

        foreach (var other in readyPlanes)
        {
            if (other == null || other == current)
                continue;

            float dist = Vector3.Distance(
                current.transform.position,
                other.transform.position
            );

            if (dist < checkDistance)
            {
                // check direction (ahead only)
                Vector3 dir = (other.transform.position - current.transform.position).normalized;

                float dot = Vector3.Dot(current.transform.forward, dir);

                if (dot > 0.5f) // in front
                {
                    return true; // 🚫 blocked
                }
            }
        }

        return false; // ✅ clear
    }


    public List<PlaneController> readyPlanes = new List<PlaneController>();

    public void RegisterReadyPlane(PlaneController plane)
    {
        if (!readyPlanes.Contains(plane))
            readyPlanes.Add(plane);
    }

    public void OnPlaneReadyForTakeoff(PlaneController plane)
    {
        FlightData flight = FindFlight(plane);

        if (flight != null)
        {
            flight.state = FlightState.ReadyForTakeoff;

            if (flight.buttonText != null)
                flight.buttonText.text = flight.flightID + " (Ready Takeoff)";

            Debug.Log("Ready for takeoff: " + flight.flightID);
        }
    }

    public void OnTakeoffButton()
    {
        if (selectedFlight == null)
        {
            Debug.Log("No flight selected");
            return;
        }

        if (selectedFlight.state != FlightState.ReadyForTakeoff)
        {
            Debug.Log("Flight is not ready for takeoff");
            return;
        }

        if (selectedFlight.plane == null)
        {
            Debug.Log("Plane not assigned");
            return;
        }

        if (runwayBusy)
        {
            Debug.Log("Runway busy, cannot takeoff");
            return;
        }

        runwayBusy = true;

        selectedFlight.state = FlightState.Takeoff;

        if (selectedFlight.buttonText != null)
            selectedFlight.buttonText.text = selectedFlight.flightID + " (Takeoff)";

        selectedFlight.plane.StartTakeoff(takeoffPath);

        Debug.Log("Takeoff cleared for: " + selectedFlight.flightID);
    }

    public void OnPlaneTakeoffComplete(PlaneController plane)
    {
        FlightData flight = FindFlight(plane);

        if (flight != null)
        {
            // Destroy flight button UI
            if (flight.buttonObj != null)
            {
                Destroy(flight.buttonObj);
                flight.buttonObj = null;
                flight.buttonText = null;
            }

            // Destroy service button if still exists
            if (flight.serviceButtonObj != null)
            {
                Destroy(flight.serviceButtonObj);
                flight.serviceButtonObj = null;
            }

            // Remove from flight list
            upcomingFlights.Remove(flight);

            // Clear selected flight if this was selected
            if (selectedFlight == flight)
            {
                selectedFlight = null;
            }

            Debug.Log("Flight completed and UI removed: " + flight.flightID);
        }
    }

}
