using UnityEngine;

public class Kohlenstoffdioxidverbrauch : MonoBehaviour
{
    Konstanten ks;
    Kohlenstoffdioxidproduktion kdp;

    float pflanzen_kohlenstoff_verbrauch = 0f;

    public bool isCO2ScubberBroken = false;

    public void StartKDV()
    {
        ks = this.GetComponent<Konstanten>();
        kdp = this.GetComponent<Kohlenstoffdioxidproduktion>();

        //Kohlenstoffdioxidverbrauch der Pflanzen berechnen
        pflanzen_kohlenstoff_verbrauch = (0.094f / 75f) * ks.anbaufläche; //Kohlenstoffverbrauch in kg/h

        //Kohlenstoffverbrauchende Module in der Zeit anpassen
        pflanzen_kohlenstoff_verbrauch *= ks.zeiteinheitsverschieber;
        ks.co2_scubber_verbrauch *= ks.zeiteinheitsverschieber;
    }

    public void Subtract_Used_Carbon()
    {
        kdp.aktueller_co2_stand -= pflanzen_kohlenstoff_verbrauch;

        if(!isCO2ScubberBroken)
        {
            kdp.aktueller_co2_stand -= ks.co2_scubber_verbrauch;
        }
    }
}
