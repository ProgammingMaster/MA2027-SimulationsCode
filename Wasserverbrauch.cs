using UnityEngine;

public class Wasserverbrauch : MonoBehaviour
{
    Konstanten ks;
    Base_Death bd;
    Wasserproduktion wp;
    Sauerstoffproduktion ssp;

    public bool show_waterlevel = false;

    //Wasserverbrauchende Elemente
    float landwirtschaft_verbrauchswert_wasser = 0f;    

    float[] wasserverbrauchswerte;
    
    [Header("Read only:")] public float aktuell_verfügbares_wasser = 0f;
    [Header("Read only:")] public float totaler_wasserverbrauch = 0f;

    public void StartWV()
    {
        ks = this.GetComponent<Konstanten>();
        bd = this.GetComponent<Base_Death>();
        wp = this.GetComponent<Wasserproduktion>();
        ssp = this.GetComponent<Sauerstoffproduktion>();

        aktuell_verfügbares_wasser = ks.max_wasser_kapazität;

        //Verbrauch Berechnen
        landwirtschaft_verbrauchswert_wasser = (ks.wasser_pro_kubikmeter_für_fruchtbaren_boden * ks.anbaufläche) / 24f; //L pro m^2 pro Stunde
        ks.trinkwasserverbrauch = (ks.trinkwasserverbrauch / 24f) * ks.anzahl_menschen; //Trinkwasserverbrauch pro Stunde für alle Menschen
        ks.menschlicher_wasserverbrauch = (ks.menschlicher_wasserverbrauch / 24f) * ks.anzahl_menschen; //Menschlicher Verbrauch pro Stunde für alle Menschen

        //Alle Wasserverbrauchenden Module
        wasserverbrauchswerte = new float[] {
            landwirtschaft_verbrauchswert_wasser, 
            ks.trinkwasserverbrauch, 
            ks.menschlicher_wasserverbrauch
        };

        //Zeitanpassung der Wasserverbrauchenden Modulen
        for(int i = 0; i < wasserverbrauchswerte.Length; i++)
        {
            wasserverbrauchswerte[i] *= ks.zeiteinheitsverschieber;
        }
    }

    public void UpdateWaterLevel()
    {
        totaler_wasserverbrauch = 0f;

        for(int i = 0; i < wasserverbrauchswerte.Length; i++)
        {
            totaler_wasserverbrauch += wasserverbrauchswerte[i];
        }

        totaler_wasserverbrauch += ssp.wasserverbrauch_wasserelektrolyse;

        //Berechnen neuer Wasserstand
        aktuell_verfügbares_wasser -= totaler_wasserverbrauch;
        wp.Add_Produced_Water();

        if(show_waterlevel)
        {
            Debug.Log(aktuell_verfügbares_wasser);
        }

        if(aktuell_verfügbares_wasser <= 0f) {
            aktuell_verfügbares_wasser = 0f;
            bd.Death("we ran out of water.");
        } else if(aktuell_verfügbares_wasser >= ks.max_wasser_kapazität)
        {
            aktuell_verfügbares_wasser = ks.max_wasser_kapazität;
        }
    }
}
