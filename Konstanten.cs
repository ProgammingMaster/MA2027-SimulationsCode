using UnityEngine;

public class Konstanten : MonoBehaviour
{
    //Standort
    [Header("---- Standort ----")]
    [Space(10)]

    public float breitengrad = 90f;
    public float längengrad = 0f;
    public bool isInCrater = false;
    public float kraterrand_höhe = 0f; //in m
    public float kraterrand_entfernung = 0f; //in m
    public float Water_per_kg = 0.003f; //in L/kg


    //Umwelt
    [Header("---- Umwelt ----")]
    [Space(10)]

    public float mondUmlaufzeit = 29.53f; //Umlaufzeit des Mondes in Tagen
    public float mondRotationsachse = 6.68f; //in °
    public float solarIntensity = 1.361f; //in kW/m^2
    public float staubbedeckungSteigung = 0.002f;
    public float surfaceAlbedo = 0.12f; //als Vereinfachung wird von einem Oberflächen-Albedo von 0.12 gerechnet
    public float stefanBoltzmannKonstante = 5.670374419e-8f; //in W/(m^2 * K^4)
    public float emissivity = 0.95f; //Vereinfachter Wert, wie viel Wärme der Mondboden abgibt
    public float tempAdjust = 0.0001f; //Legt fest, wie stark sich die Temperatur pro Zeitschritt anpassen kann
    public float minimumTemp = 100f;


    //Basis
    [Header("---- Basis ----")]
    [Space(10)]

    public float innenvolumen_Basis = 780f;

    //Fehlerwahrscheinlichkeiten
    [Header("---- Fehlerwahrscheinlichkeiten ----")]
    [Space(10)]

    //(1 : vorhandene zahl)
    public int fehlerwahrscheinlichkeit_solar = 18100; //pro Tag (1 : zahl)
    public int fehlerwahrscheinlichkeit_insitu = 3426; //pro Tag
    public int fehlerwahrscheinlichkeit_wasserrecycling = 7114; //pro Tag
    public int fehlerwahrscheinlichkeit_comms = 18100; //pro Tag
    public int fehlerwahrscheinlichkeit_CO2Scrubber = 7114; //pro Tag
    public int fehlerwahrscheinlichkeit_wasserelektrolyse = 7114; //pro Tag
    public int fehlerwahrscheinlichkeit_batterie = 7114; //pro Tag
    public int fehlerwahrscheinlichkeit_reaktor = 3650000; //pro Tag

    
    //Solarpanels
    [Header("---- Solarpanels ----")]
    [Space(10)]

    public int anzahl_solarpanels = 10;
    public float fläche_solarpanel = 6; //in m^2
    public float wirkungsgrad_solarpanel = 0.25f;
    public float max_erwünschte_bedeckung = 0.5f; //wenn das Solarpanel zu [Zahl * 100]% mit Staub bedeckt ist, sollte es auf zufälligen Aussenmissionen geputzt werden
    public float putzgenauigkeit = 0.8f;


    //Batterie
    [Header("---- Batterie ----")]
    [Space(10)]

    public float max_batterie_kapazität = 4000f; //in kWh
    public float ladeeffizienz = 0.9f;


    //Reaktor
    [Header("---- Reaktor ----")]
    [Space(10)]

    public int max_leistung = 40; //in kWh
    public int max_laufzeit = 10; //in Jahre


    //Menschen
    [Header("---- Menschen ----")]
    [Space(10)]

    public int anzahl_menschen = 6;
    public float arbeitsbeginn = 6.00f;
    public float arbeitsende = 19.00f;
    public float schlafenszeit = 22.00f;
    public int aussenmissionwahrscheinlichkeit = 3; //P = 1:[Zahl]
    public float trinkwasserverbrauch = 3f; //L pro Tag pro Person
    public float menschlicher_wasserverbrauch = 1.5f; //L pro Tag pro Person
    public float nahrungsverbrauch = 1.25f; //pro Person pro Tag


    //Wasser
    [Header("---- Wasser ----")]
    [Space(10)]

    public float max_wasser_kapazität = 5000f; //in L
    public float effizienz_wasserrecycling = 0.9788f;
    public float max_regolith = 100f; //in Kg/h
    public float stromverbrauch_elektrolyse = 5.6f; //in kWh pro Kg Sauerstoff
    public float stromverbrauch_wasserrecycler = 0.743f; //in kW/L
    public float stromverbrauch_insitu = 3f; //in kW

    
    //Sauerstoff
    [Header("---- Sauerstoff ----")]
    [Space(10)]

    public float max_sauerstoff_kapazität = 1000f; //in kg
    public float effizienz_wasserelektrolyse = 0.85f;
    public float max_sauerstoff_pro_liter = 0.2f; //in kg


    [Header("---- Kohlenstoffdioxid ---")]
    [Space(10)]

    public float CO2Scrubber_Stromverbrauch = 0.5f; //in kWh
    public float co2_scubber_verbrauch = 0.125f; //in kg/h


    //Nahrung
    [Header("---- Nahrung ----")]
    [Space(10)]

    public float anbaufläche = 75f; //in m^2
    public float wasser_pro_kubikmeter_für_fruchtbaren_boden = 4f; //in L
    public float ertrag = 3200f; //in kg/Jahr
    public float max_essen_kapazität = 1000f; //in kg


    //Zeit
    [Header("---- Zeit ----")]
    [Space(10)]

    public float zeiteinheitsverschieber = 1f;
    //1: ein Simulationsschritt = eine Stunde
    //24: ein Simulationsschritt = ein Tag
    //24 * 7: ein Simulationsschritt = eine Woche
    //24 * 365: ein Simulationsschritt = ein Jahr
    //...
    public float zeitschritt = 1f;
    //1: Ein Simulationsschritt = 1 Sekunde
}
