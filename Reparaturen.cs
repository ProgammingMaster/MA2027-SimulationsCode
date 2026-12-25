using UnityEngine;

public class Reparaturen : MonoBehaviour
{
    Konstanten ks;
    Ersatzteillager el;
    Stromproduktion sp;
    Stromverbrauch sv;
    Sauerstoffproduktion ssp;
    Sauerstoffverbrauch ssv;
    Kohlenstoffdioxidverbrauch kdp;
    Wasserproduktion wp;
    Systemausfälle sa;

    bool go = true;

    public bool insitu = false;
    public bool waterRecycling = false;
    public bool comms = false;
    public bool CO2 = false;
    public bool elecrolysis = false;
    public bool reactor = false;
    public bool solar = false;
    public bool battery = false;

    public void StartReparaturen()
    {
        ks = this.GetComponent<Konstanten>();
        el = this.GetComponent<Ersatzteillager>();
        sp = this.GetComponent<Stromproduktion>();
        sv = this.GetComponent<Stromverbrauch>();
        ssp = this.GetComponent<Sauerstoffproduktion>();
        ssv = this.GetComponent<Sauerstoffverbrauch>();
        kdp = this.GetComponent<Kohlenstoffdioxidverbrauch>();
        wp = this.GetComponent<Wasserproduktion>();
        sa = this.GetComponent<Systemausfälle>();
    }

    public void CheckRepairs()
    {
        if(wp.isInsituBroken)
        {
            if(go)
            {
                ssv.Aussenmission(2, 1, "", 1);
                go = false;
            }

            if(insitu)
            {
                if(el.kabel >= 1 && el.ersatzteil_wasserproduktion >= 1){
                    wp.isInsituBroken = false;

                    el.kabel -= 1;
                    el.ersatzteil_wasserproduktion -= 1;

                    Debug.Log("Insitu fixed!");
                } else{
                    Debug.Log("Not enough spare parts to fix water recycling!");
                }

                insitu = false;
                go = true;
            }
        }

        if(wp.isWaterRecyclingBroken)
        {
            if(go)
            {
                ssv.Aussenmission(3, 2, "", 2);
                go = false;
            }

            if(waterRecycling)
            {
                if(el.kabel >= 2 && el.ersatzteil_wasserproduktion >= 2){
                    wp.isWaterRecyclingBroken = false;

                    el.kabel -= 2;
                    el.ersatzteil_wasserproduktion -= 2;

                    Debug.Log("Water recycling fixed!");
                } else{
                    Debug.Log("Not enough spare parts to fix water recycling!");
                }

                waterRecycling = false;
                go = true;
            }
        }

        if(sv.isCommsBroken)
        {
            if(go)
            {
                ssv.Aussenmission(2, 2, "", 3);
                go = false;
            }

            if(comms)
            {
                if(el.kabel >= 5 && el.ersatzteil_kommunikation >= 3){
                    sv.isCommsBroken = false;

                    el.kabel -= 5;
                    el.ersatzteil_kommunikation -= 3;

                    Debug.Log("Comms fixed!");
                } else{
                    Debug.Log("Not enough spare parts to fix comms!");
                }

                comms = false;
                go = true;
            }
        }

        if(kdp.isCO2ScubberBroken)
        {
            if(go)
            {
                ssv.Aussenmission(2, 1, "", 4);
                go = false;
            }

            if(CO2)
            {
                if(el.kabel >= 2 && el.ersatzteil_co2Scubbing >= 2){
                    kdp.isCO2ScubberBroken = false;

                    el.kabel -= 2;
                    el.ersatzteil_co2Scubbing -= 2;

                    Debug.Log("CO2 scrubber fixed!");
                } else{
                    Debug.Log("Not enough spare part to fix the CO2 scrubber!");
                }

                CO2 = false;
                go = true;
            }
        }

        if(ssp.isElectrolysisBroken)
        {
            if(go)
            {
                ssv.Aussenmission(3, 1, "", 5);
                go = false;
            }

            if(elecrolysis)
            {
                if(el.rohr >= 2 && el.kabel >= 2 && el.ersatzteil_wasserelektrolyse >= 2){
                    ssp.isElectrolysisBroken = false;

                    el.rohr -= 2;
                    el.kabel -= 2;
                    el.ersatzteil_wasserelektrolyse -= 2;

                    Debug.Log("Water electrolysis fixed!");
                } else{
                    Debug.Log("Not enough spare part to fix water electolysis!");
                }

                elecrolysis = false;
                go = true;
            }
        }

        if(sp.isBroken)
        {
            if(go)
            {
                ssv.Aussenmission(6, 3, "", 6);
                go = false;
            }

            if(reactor)
            {
                if(el.kabel >= 10 && el.ersatzteil_reaktor >= 5){
                    sp.isBroken = false;

                    el.kabel -= 10;
                    el.ersatzteil_reaktor -= 5;

                    Debug.Log("Reaktor fixed!");
                } else{
                    Debug.Log("Not enough spare parts to fix reactor!");
                }

                reactor = false;
                go = true;
            }
        }

        if(sa.total_failed_solarpanels > 0)
        {
            if(go)
            {
                ssv.Aussenmission(1, 1, "", 7);
                go = false;
            }

            if(solar)
            {
                if(el.kabel >= 2 && el.photovoltaikeinheit >= 3){
                    sa.total_failed_solarpanels--;

                    el.kabel -= 2;
                    el.photovoltaikeinheit -= 3;

                    Debug.Log("Solar panel fixed!");
                } else{
                    Debug.Log("Not enough spare parts to fix solar panels!");
                }

                solar = false;
                go = true;
            }
        }

        if(sv.isBatteryBroken)
        {
            if(go)
            {
                ssv.Aussenmission(4, 2, "", 8);
                go = false;
            }

            if(battery)
            {
                if(el.kabel >= 5 && el.ersatzteil_batterie >= 3){
                    sv.isBatteryBroken = false;

                    el.kabel -= 5;
                    el.ersatzteil_batterie -= 3;

                    Debug.Log("Battery fixed!");
                } else{
                    Debug.Log("Not enough spare parts to fix battery!");
                }

                battery = false;
                go = true;
            }
        }
    }
}
