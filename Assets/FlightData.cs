using UnityEngine;
using TMPro;

public class FlightData
{
    public string flightID;
    public float remainingTime;
    public bool isHandled;
    public bool isDelayed;

    public GameObject buttonObj;
    public TMP_Text buttonText;

    
    public PlaneController plane;

   
    public FlightState state;
    public GameObject serviceButtonObj;
}