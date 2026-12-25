using UnityEngine;

public class Kohlenstoffdioxidproduktion : MonoBehaviour
{
    Konstanten ks;
    Base_Death bd;
    Sauerstoffverbrauch ssv;
    Kohlenstoffdioxidverbrauch kdv;
    CalculateHours ch;

    public bool show_co2_level = false;

    public float kohlenstoffproduktion_schlafen = 0.016f; //in kg/h
    public float kohlenstoffproduktion_ruhe = 0.02f; //in kg/h
    public float kohlenstoffproduktion_arbeiten = 0.028f; //in kg/h
    public float kohlenstoffproduktion_sport = 0.064f; //in kg/h
    public float kohlenstoffproduktion_aussenmission = 0.048f; //in kg/h

    [Header("Read only:")] public float aktueller_co2_stand = 0f;

    float max_kohlenstoff_menge = 0f;
    
    float kohlenstoffproduktion_normal = 0f;
    float kohlenstoffproduktion_mit_aussenmission = 0f;

    public void StartKDP()
    {
        ks = this.GetComponent<Konstanten>();
        bd = this.GetComponent<Base_Death>();
        ssv = this.GetComponent<Sauerstoffverbrauch>();
        kdv = this.GetComponent<Kohlenstoffdioxidverbrauch>();
        ch = this.GetComponent<CalculateHours>();
        
        //Tatsächliches Innenvolumen abhängig von Anbaufläche berechnen
        ks.innenvolumen_Basis -= 225f; //Volumen des Greenhouses bei einer Fläche von 75m^2 abziehen
        ks.innenvolumen_Basis += (ks.anbaufläche * 3f); //Neues Volumen abhängig von Anbaufläche dazurechnen

        //Maximaler CO2wert Berechnen:
        max_kohlenstoff_menge = (5.6f / 780f) * ks.innenvolumen_Basis;

        //Kohlenstoffdioxidproduktion berechnen
        kohlenstoffproduktion_normal = 
            (kohlenstoffproduktion_schlafen * ch.total_stunden_schlafen) +
            (kohlenstoffproduktion_ruhe * ch.total_stunden_ruhe) +
            (kohlenstoffproduktion_arbeiten * ch.total_stunden_arbeiten) +
            (kohlenstoffproduktion_sport * ch.total_stunden_sport); //Kohlenstoffdioxidproduktion pro Person pro Tag
        
        kohlenstoffproduktion_normal *= ks.anzahl_menschen; //Kohlenstoffdioxidproduktion pro Tag für alle Menschen
        kohlenstoffproduktion_normal /= 24f; //Kohlenstoffdioxidproduktion pro Stunde für alle Menschen

        //In der Zeit anpassen
        kohlenstoffproduktion_normal *= ks.zeiteinheitsverschieber;
    }

    public void UpdateCO2Level()
    {
        if(ssv.isAussenmission){
            kohlenstoffproduktion_mit_aussenmission = 
            (kohlenstoffproduktion_schlafen * ch.total_stunden_schlafen) +
            (kohlenstoffproduktion_ruhe * ch.total_stunden_ruhe) +
            (kohlenstoffproduktion_aussenmission * ch.total_stunden_arbeiten) +
            (kohlenstoffproduktion_sport * ch.total_stunden_sport);

            kohlenstoffproduktion_mit_aussenmission *= ssv.eva_people;
            kohlenstoffproduktion_mit_aussenmission /= 24f;
            kohlenstoffproduktion_mit_aussenmission *= ks.zeiteinheitsverschieber;

            kohlenstoffproduktion_mit_aussenmission += ((ks.anzahl_menschen - ssv.eva_people) * (kohlenstoffproduktion_normal / ks.anzahl_menschen));

            //neuer Kohlenstoffstand berechnen:
            aktueller_co2_stand += kohlenstoffproduktion_mit_aussenmission;
        } else{
            aktueller_co2_stand += kohlenstoffproduktion_normal;
        }
        
        kdv.Subtract_Used_Carbon();

        if(show_co2_level)
        {
            Debug.Log(aktueller_co2_stand);
        }

        if(aktueller_co2_stand >= max_kohlenstoff_menge) {
            aktueller_co2_stand = max_kohlenstoff_menge;
            bd.Death("of too high CO2 concentration.");
        } else if(aktueller_co2_stand <= 0f){
            aktueller_co2_stand = 0f;
        }
    }
}
