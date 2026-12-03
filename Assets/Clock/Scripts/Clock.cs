using UnityEngine;

// Read device local time directly: pause, resume and timezone changes cannot cause drift.
public class Clock : MonoBehaviour
{
    public int minutes, hour, seconds;
    public bool realTime = true;
    public GameObject pointerSeconds, pointerMinutes, pointerHours;
    public float clockSpeed = 1f;
    private double simulatedSeconds;

    void OnEnable() { simulatedSeconds = hour * 3600d + minutes * 60d + seconds; Update(); }
    void Update() { SyncTime(); }
    public void SyncTime()
    {
        double time;
        if (realTime) time = System.DateTime.Now.TimeOfDay.TotalSeconds;
        else { simulatedSeconds += Time.unscaledDeltaTime * clockSpeed; time = simulatedSeconds; }
        hour = (int)(time / 3600) % 24;
        minutes = (int)(time / 60) % 60;
        seconds = (int)time % 60;
        SetHand(pointerSeconds, (float)(time % 60 * 6));
        SetHand(pointerMinutes, (float)(time / 60 % 60 * 6));
        SetHand(pointerHours, (float)(time / 3600 % 12 * 30));
    }
    static void SetHand(GameObject hand, float angle)
    {
        if (hand != null) hand.transform.localRotation = Quaternion.Euler(0, 0, angle);
    }
}
