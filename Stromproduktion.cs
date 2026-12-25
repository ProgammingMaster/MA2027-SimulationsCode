using UnityEngine;

public class Stromproduktion : MonoBehaviour
{
    Konstanten ks;
    Stromverbrauch sv;
    DayCounter dc;
    Umweltbedingungen ub;
    Systemausfälle sa;

    public float stromproduktion_Reaktor = 0f;
    public float stromproduktion_Solar = 0f;

    [Header("Read only:")] public bool isBroken = false;
    public float staubbedeckung = 0f;
    public float amountCleaned = 0f;

    public void StartSP()
    {
        ks = this.GetComponent<Konstanten>();
        sv = this.GetComponent<Stromverbrauch>();
        dc = this.GetComponent<DayCounter>();
        ub = this.GetComponent<Umweltbedingungen>();
        sa = this.GetComponent<Systemausfälle>();
    }

    public void CalculateDust()
    {
        if(staubbedeckung < 1)
        {
            staubbedeckung = (ks.staubbedeckungSteigung * dc.dayCounter) - amountCleaned;
        }
    }

    public void AddProducedElec()
    {
        if(dc.dayCounter > ks.max_laufzeit * 365){ //After 10J the reactor runs out of fuel
            stromproduktion_Reaktor = 0;
            isBroken = true;
        } else{
            //Stromproduktion berechnen
            stromproduktion_Reaktor = ks.max_leistung;
            
            //Modul in der Zeit anpassen
            stromproduktion_Reaktor *= ks.zeiteinheitsverschieber;
        }

        if(ub.isAboveTerrain){
            if(Mathf.Abs(ks.breitengrad) < 45f){ //Wenn der Breitengrad kleiner (näher am Pol) als 45° ist, wird von senkrechten Panels ausgegangen; ansonsten von waagerechten
                stromproduktion_Solar = ks.solarIntensity * ks.fläche_solarpanel * ks.wirkungsgrad_solarpanel * Mathf.Sin(ub.N.x * Mathf.Deg2Rad) * (1 - staubbedeckung); //Leistung pro Solarpanel
            } else{
                stromproduktion_Solar = ks.solarIntensity * ks.fläche_solarpanel * ks.wirkungsgrad_solarpanel * Mathf.Cos(ub.N.x * Mathf.Deg2Rad) * (1 - staubbedeckung); //Leistung pro Solarpanel
            }
            
            stromproduktion_Solar *= (ks.anzahl_solarpanels - sa.total_failed_solarpanels);
            stromproduktion_Solar *= ks.zeiteinheitsverschieber;
        } else{
            stromproduktion_Solar = 0f;
        }

        if(isBroken){
            stromproduktion_Reaktor = 0;
        } else{
            stromproduktion_Reaktor = ks.max_leistung * ks.zeiteinheitsverschieber;
        }

        sv.aktueller_ladestand += stromproduktion_Reaktor * ks.ladeeffizienz;
        sv.aktueller_ladestand += stromproduktion_Solar * ks.ladeeffizienz;
    }
}
