using UnityEngine;

public class Path : MonoBehaviour
{
    public Transform[] waypoints;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
        }
    }
}