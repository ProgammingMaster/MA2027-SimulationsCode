using UnityEngine;

public class DayCounter : MonoBehaviour
{
    Konstanten ks;

    public float dayCounter = 0f;

    public void StartDayCounter()
    {
        ks = this.GetComponent<Konstanten>();
    }

    public void CalculateDays()
    {
        dayCounter += 1f * (ks.zeiteinheitsverschieber / 24f); //für grosse zeiteinheitsverschieber nicht genau
    }
}
