using UnityEngine;

public class Systemausfälle : MonoBehaviour
{
    Konstanten ks;
    DayCounter dc;

    Stromproduktion sp;
    Stromverbrauch sv;
    Sauerstoffproduktion ssp;
    Sauerstoffverbrauch ssv;
    Kohlenstoffdioxidverbrauch kdp;
    Wasserproduktion wp;

    int lastCheckedDay = 0;

    public int total_failed_solarpanels = 0;

    public void StartSystemausfälle()
    {
        ks = this.GetComponent<Konstanten>();
        dc = this.GetComponent<DayCounter>();

        sp = this.GetComponent<Stromproduktion>();
        sv = this.GetComponent<Stromverbrauch>();
        ssp = this.GetComponent<Sauerstoffproduktion>();
        ssv = this.GetComponent<Sauerstoffverbrauch>();
        kdp = this.GetComponent<Kohlenstoffdioxidverbrauch>();
        wp = this.GetComponent<Wasserproduktion>();
    }

    public void CheckSystemFailiure()
    {
        while(lastCheckedDay < Mathf.FloorToInt(dc.dayCounter))
        {
            lastCheckedDay++;
            
            for(int i = 0; i < ks.anzahl_solarpanels; i++)
            {
                if(Random.Range(0, ks.fehlerwahrscheinlichkeit_solar) == 0)
                {
                    Debug.Log("System failiure: Solarpanel");
                    
                    if(total_failed_solarpanels < ks.anzahl_solarpanels)
                    {
                        total_failed_solarpanels++;
                    }
                }
            }

            if(Random.Range(0, ks.fehlerwahrscheinlichkeit_insitu) == 0)
            {
                Debug.Log("System failiure: insitu");

                wp.isInsituBroken = true;
            }

            if(Random.Range(0, ks.fehlerwahrscheinlichkeit_wasserrecycling) == 0)
            {
                Debug.Log("System failiure: Water recycling");

                wp.isWaterRecyclingBroken = true;
            }

            if(Random.Range(0, ks.fehlerwahrscheinlichkeit_comms) == 0)
            {
                Debug.Log("System failiure: Comms");

                sv.isCommsBroken = true;
            }

            if(Random.Range(0, ks.fehlerwahrscheinlichkeit_CO2Scrubber) == 0)
            {
                Debug.Log("System failiure: CO2 scrubber");

                kdp.isCO2ScubberBroken = true;
            }

            if(Random.Range(0, ks.fehlerwahrscheinlichkeit_wasserelektrolyse) == 0)
            {
                Debug.Log("System failiure: Water elecrolysis");

                ssp.isElectrolysisBroken = true;
            }

            if(Random.Range(0, ks.fehlerwahrscheinlichkeit_batterie) == 0)
            {
                Debug.Log("System failiure: Battery");

                sv.isBatteryBroken = true;
            }

            if(Random.Range(0, ks.fehlerwahrscheinlichkeit_reaktor) == 0)
            {
                Debug.Log("System failiure: Reactor");

                sp.isBroken = true;
            }

            if(Random.Range(0, ks.aussenmissionwahrscheinlichkeit) == 0)
            {                
                if(sp.staubbedeckung > ks.max_erwünschte_bedeckung)
                {
                    sp.amountCleaned = sp.amountCleaned + (sp.staubbedeckung * ks.putzgenauigkeit);
                }

                ssv.Aussenmission(2, 1, "", 0);
            }
        }
    }
}
