using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class Simulationcontroller : MonoBehaviour
{
    Konstanten ks;
    Base_Death bd;
    Stromverbrauch sv;
    Stromproduktion sp;
    DayCounter dc;
    Wasserverbrauch wv;
    Wasserproduktion wp;
    Sauerstoffverbrauch ssv;
    Sauerstoffproduktion ssp;
    Kohlenstoffdioxidproduktion kdp;
    Kohlenstoffdioxidverbrauch kdv;
    Nahrungsproduktion np;
    Nahrungsverbrauch nv;
    Simulationcontroller sc;
    CalculateHours ch;
    Systemausfälle sa;
    Reparaturen rt;
    Umweltbedingungen ub;

    public float startDelay = 1f; //in s

    void Start()
    {
        StartCoroutine(Simulation());
    }

    IEnumerator Simulation()
    {
        ks = this.GetComponent<Konstanten>();
        bd = this.GetComponent<Base_Death>();
        sv = this.GetComponent<Stromverbrauch>();
        sp = this.GetComponent<Stromproduktion>();
        dc = this.GetComponent<DayCounter>();
        wv = this.GetComponent<Wasserverbrauch>();
        wp = this.GetComponent<Wasserproduktion>();
        ssv = this.GetComponent<Sauerstoffverbrauch>();
        ssp = this.GetComponent<Sauerstoffproduktion>();
        kdp = this.GetComponent<Kohlenstoffdioxidproduktion>();
        kdv = this.GetComponent<Kohlenstoffdioxidverbrauch>();
        np = this.GetComponent<Nahrungsproduktion>();
        nv = this.GetComponent<Nahrungsverbrauch>();
        sc = this.GetComponent<Simulationcontroller>();
        ch = this.GetComponent<CalculateHours>();
        sa = this.GetComponent<Systemausfälle>();
        rt = this.GetComponent<Reparaturen>();
        ub = this.GetComponent<Umweltbedingungen>();

        //Run all the start Scripts
        ub.StartUmwelt();
        ch.HoursCalc();
        ssv.StartSSV();
        kdp.StartKDP();
        bd.StartBaseDeath();
        dc.StartDayCounter();
        kdv.StartKDV();
        np.StartNP();
        nv.StartNV();
        ssp.StartSSP();
        sp.StartSP();
        sv.StartSV();
        wp.StartWP();
        wv.StartWV();
        sa.StartSystemausfälle();
        rt.StartReparaturen();

        yield return new WaitForSecondsRealtime(startDelay); //Starting delay

        while(!bd.dead) //repeat until the base is dead
        {
            dc.CalculateDays();

            //Umwelt
            ub.MoveSun();
            ub.CalculateTemperature();
            ub.TerrainCheck();
            sp.CalculateDust();
            
            kdp.UpdateCO2Level();
            ssv.UpdateOxygenLevel();
            wv.UpdateWaterLevel();
            np.UpdateFood();
            sv.UpdateBattery();

            rt.CheckRepairs();
            sa.CheckSystemFailiure();

            yield return new WaitForSecondsRealtime(ks.zeitschritt);
        }
    }
}
