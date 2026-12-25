using UnityEngine;

public class Sauerstoffproduktion : MonoBehaviour
{
    Konstanten ks;
    Sauerstoffverbrauch ssv;

    float pflanzen_sauerstoff = 0f;
    float effective_max_sauerstoff_pro_liter = 0f;

    [Header("Read only:")] public float elektrolyse_sauerstoff = 0f;   
    [Header("Read only:")] public float wasserverbrauch_wasserelektrolyse = 0f;

    public bool isElectrolysisBroken = false;

    public void StartSSP()
    {
        ks = this.GetComponent<Konstanten>();
        ssv = this.GetComponent<Sauerstoffverbrauch>();

        //Sauerstoffproduktion der Pflanzen berechnen
        pflanzen_sauerstoff = (0.068f / 75f) * ks.anbaufläche; //Sauerstoffproduktion in kg/h

        //Sauerstoffproduktion Elektrolyse berechnen
        effective_max_sauerstoff_pro_liter = ks.max_sauerstoff_pro_liter * ks.effizienz_wasserelektrolyse;

        //Sauerstoffproduzierende Module in der Zeit anpassen
        pflanzen_sauerstoff *= ks.zeiteinheitsverschieber;
    }

    public void Add_Produced_Oxygen()
    {
        ssv.aktuell_verfügbarer_sauerstoff += pflanzen_sauerstoff;

        if(ssv.aktuell_verfügbarer_sauerstoff < ks.max_sauerstoff_kapazität)
        {
            if(isElectrolysisBroken){
                elektrolyse_sauerstoff = 0f;
                wasserverbrauch_wasserelektrolyse = 0f;
            } else{
                elektrolyse_sauerstoff = ks.max_sauerstoff_kapazität - ssv.aktuell_verfügbarer_sauerstoff; //Sauerstoffproduktion Elektrolyse in Kg
                wasserverbrauch_wasserelektrolyse = elektrolyse_sauerstoff / effective_max_sauerstoff_pro_liter; //Wasserverbrauch Elektrolyse pro Simulationsschritt beliebiger Grösse

                ssv.aktuell_verfügbarer_sauerstoff += elektrolyse_sauerstoff;
            }
        }
    }
}
