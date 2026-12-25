using UnityEngine;

public class CalculateHours : MonoBehaviour
{
    Konstanten ks;

    [Header("Read only:")]
    public float total_stunden_schlafen = 0f;
    public float total_stunden_ruhe = 0f;
    public float total_stunden_sport = 2f;
    public float total_stunden_arbeiten = 0f;

    public void HoursCalc()
    {
        ks = this.GetComponent<Konstanten>();

        total_stunden_schlafen = (ks.arbeitsbeginn + 24f) - ks.schlafenszeit;
        total_stunden_ruhe = ks.schlafenszeit - ks.arbeitsende;
        total_stunden_arbeiten = 24f - total_stunden_schlafen - total_stunden_ruhe - total_stunden_sport;
    }
}
