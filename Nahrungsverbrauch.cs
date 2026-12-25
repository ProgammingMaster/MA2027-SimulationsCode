using UnityEngine;

public class Nahrungsverbrauch : MonoBehaviour
{
    Konstanten ks;
    Nahrungsproduktion np;

    public void StartNV()
    {
        ks = this.GetComponent<Konstanten>();
        np = this.GetComponent<Nahrungsproduktion>();

        //Nahrungsverbrauch berechnen
        ks.nahrungsverbrauch *= ks.anzahl_menschen; //kg pro Tag für alle Menschen
        ks.nahrungsverbrauch /= 24f; //kg pro Stunde für alle Menschen

        //in der Zeit anpassen
        ks.nahrungsverbrauch *= ks.zeiteinheitsverschieber;
    }

    public void Subtract_Used_Food()
    {
        np.aktuell_verfügbares_essen -= ks.nahrungsverbrauch;
    }
}
