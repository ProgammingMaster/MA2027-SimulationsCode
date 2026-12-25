using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class Stromverbrauch : MonoBehaviour
{
    Konstanten ks;
    Base_Death bd;
    Sauerstoffproduktion ssp;
    Wasserproduktion wp;
    Stromproduktion sp;
    Kohlenstoffdioxidverbrauch kdp;
    
    public bool show_battery_level = false;

    //Basis module
    public float landwirtschaft_verbrauchswert_strom = 0f; //in kWh
    public float insitu_verbrauchswert_strom = 3f; //in kWh
    public float wasserrecycler_verbrauchswert_strom = 0f;
    public float co2_scubber_verbrauchswert_strom = 0f; //in kWh
    float stromverbrauch_wasserelektrolyse = 0f;

    float basismodule_stromverbrauch = 0f;
    [SerializeField] Dictionary<string, float> modules = new Dictionary<string, float> {
        {"Schlafzimmer", 0.5f},
        {"Gym", 0.3f},
        {"Airlock", 0.5f},
        {"Verschiedene Labore", 2f},
        {"Werkstatt/Ersatzteillager", 0.8f},
        {"Lager", 0.2f},
        {"Küche/Esszimmer", 1f},
        {"Gemeinschaftsraum", 0.5f},
        {"Badezimmer", 0.5f},
        {"Kontrollzentrum + Kommunikationsraum", 1f},
        {"Zentrale Lebenserhaltung", 8}
    };

    public float[] stromverbrauchswerte;

    float totaler_stromverbrauch = 0f;

    [Header("Read only:")] public float aktueller_ladestand = 0f;

    //booleans für kaputte Systeme
    public bool isBatteryBroken = false;
    public bool isCommsBroken = false;

    public void StartSV()
    {
        ks = this.GetComponent<Konstanten>();
        bd = this.GetComponent<Base_Death>();
        ssp = this.GetComponent<Sauerstoffproduktion>();
        wp = this.GetComponent<Wasserproduktion>();
        sp = this.GetComponent<Stromproduktion>();
        kdp = this.GetComponent<Kohlenstoffdioxidverbrauch>();

        aktueller_ladestand = ks.max_batterie_kapazität;

        //Verbrauch berechnen
        landwirtschaft_verbrauchswert_strom = (6f / 75f) * ks.anbaufläche; //Stromverbrauch Landwirtschaft pro Stunde pro Fläche
        co2_scubber_verbrauchswert_strom = ks.CO2Scrubber_Stromverbrauch;

        //Alle Stromverbrauchenden Module
        stromverbrauchswerte = new float[] {
            landwirtschaft_verbrauchswert_strom,
            insitu_verbrauchswert_strom,
            wasserrecycler_verbrauchswert_strom,
            co2_scubber_verbrauchswert_strom,
            stromverbrauch_wasserelektrolyse
        };
        
        //Module in der Zeit anpassen und totaler Stromverbrauch berechnen
        for(int i = 0; i < stromverbrauchswerte.Length; i++)
        {
            stromverbrauchswerte[i] *= ks.zeiteinheitsverschieber;
        }
    }

    public void UpdateBattery()
    {
        //Stomverbrauch Elektrolyse berechnen
        stromverbrauchswerte[4] = ssp.elektrolyse_sauerstoff * ks.stromverbrauch_elektrolyse;

        //Stromverbrauch Wasserrecycler berechnen
        stromverbrauchswerte[2] = wasserrecycler_verbrauchswert_strom;

        //Kaputte Systeme einbeziehen
        if(kdp.isCO2ScubberBroken){
            stromverbrauchswerte[3] = 0f;
        } else{
            stromverbrauchswerte[3] = ks.CO2Scrubber_Stromverbrauch * ks.zeiteinheitsverschieber;
        }

        if(wp.isInsituBroken){
            stromverbrauchswerte[1] = 0f;
        } else{
            stromverbrauchswerte[1] = ks.stromverbrauch_insitu * ks.zeiteinheitsverschieber;
        }

        if(isCommsBroken){
            modules["Kommunikationsantennen"] = 0f;
            modules["Kontrollzentrum+Kommunikation"] = 0f;
        } else{
            modules["Kommunikationsantennen"] = 0.5f;
            modules["Kontrollzentrum+Kommunikation"] = 1f;
        }

        //Calculate the electric consumption of all the modules
        basismodule_stromverbrauch = 0f;
        totaler_stromverbrauch = 0f;

        foreach(var moduleValue in modules.Values)
        {
            basismodule_stromverbrauch += moduleValue;
        }

        for(int i = 0; i < stromverbrauchswerte.Length; i++)
        {
            totaler_stromverbrauch += stromverbrauchswerte[i];
        }

        totaler_stromverbrauch += basismodule_stromverbrauch;

        if(!isBatteryBroken){
            //Berechnung Ladestand
            aktueller_ladestand -= totaler_stromverbrauch;
            sp.AddProducedElec();
        } else{
            aktueller_ladestand = 0f;
            sp.AddProducedElec(); //Bei Batterieausfall gibt es nur so viel Strom, wie der Reaktor und die Solarpanels erzeugen.
            aktueller_ladestand -= totaler_stromverbrauch;
        }

        if(aktueller_ladestand < 0f){
            aktueller_ladestand = 0f;
            bd.Death("we ran out of power.");
        } else if(aktueller_ladestand >= ks.max_batterie_kapazität){
            aktueller_ladestand = ks.max_batterie_kapazität;
        }

        if(show_battery_level)
        {
            Debug.Log(aktueller_ladestand);
        }
    }
}
