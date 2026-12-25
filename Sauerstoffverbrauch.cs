using UnityEngine;

public class Sauerstoffverbrauch : MonoBehaviour
{
    Konstanten ks;
    Base_Death bd;
    Sauerstoffproduktion ssp;
    CalculateHours ch;
    Reparaturen rt;

    public bool show_oxygenlevel = false;

    public float sauerstoffverbrauch_schlafen = 0.02f; //in kg/h
    public float sauerstoffverbrauch_ruhe = 0.025f; //in kg/h
    public float sauerstoffverbrauch_arbeiten = 0.035f; //in kg/h
    public float sauerstoffverbrauch_sport = 0.08f; //in kg/h
    public float sauerstoffverbrauch_aussenmission = 0.06f; //in kg/h

    [Header("Read only:")] public float aktuell_verfügbarer_sauerstoff = 0f;

    float sauerstoffverbrauch_normal = 0f; //Sauerstoffverbrauch pro Person pro Stunde, wenn keine Aussenmission stattgefunden hat
    float sauerstoffverbrauch_mit_aussenmission = 0f;
    
    //Für Aussenmissionen
    public bool isAussenmission = false;
    public float total_aussenmissionen;
    public float starttime = 0f;
    float aussenmissionsdauer;
    public int eva_people;
    int currentIndex;

    public void StartSSV()
    {
        ks = this.GetComponent<Konstanten>();
        bd = this.GetComponent<Base_Death>();
        ssp = this.GetComponent<Sauerstoffproduktion>();
        ch = this.GetComponent<CalculateHours>();
        rt = this.GetComponent<Reparaturen>();

        aktuell_verfügbarer_sauerstoff = ks.max_sauerstoff_kapazität;

        //Sauerstoffverbrauch berechnen
        sauerstoffverbrauch_normal = 
            (sauerstoffverbrauch_schlafen * ch.total_stunden_schlafen) + 
            (sauerstoffverbrauch_ruhe * ch.total_stunden_ruhe) + 
            (sauerstoffverbrauch_arbeiten * ch.total_stunden_arbeiten) + 
            (sauerstoffverbrauch_sport * ch.total_stunden_sport); //Sauerstoffverbrauch pro Person pro Tag

        sauerstoffverbrauch_normal *= ks.anzahl_menschen; //Sauerstoffverbrauch pro Tag für alle Menschen
        sauerstoffverbrauch_normal /= 24f; //Sauerstoff pro Stunde für alle Menschen

        //Sauerstoffverbrauch in der Zeit anpassen
        sauerstoffverbrauch_normal *= ks.zeiteinheitsverschieber;
    }

    public void Aussenmission(int anzahl_personen, float dauer, string clearance, int index)
    {
        if(!isAussenmission){
            isAussenmission = true;

            aussenmissionsdauer = dauer;
            eva_people = anzahl_personen;
            currentIndex = index;

            Debug.Log("Starting EVA...");

            sauerstoffverbrauch_mit_aussenmission = 
            (sauerstoffverbrauch_schlafen * ch.total_stunden_schlafen) + 
            (sauerstoffverbrauch_ruhe * ch.total_stunden_ruhe) + 
            (sauerstoffverbrauch_aussenmission * ch.total_stunden_arbeiten) +
            (sauerstoffverbrauch_sport * ch.total_stunden_sport);

            sauerstoffverbrauch_mit_aussenmission *= anzahl_personen;
            sauerstoffverbrauch_mit_aussenmission /= 24f;
            sauerstoffverbrauch_mit_aussenmission *= ks.zeiteinheitsverschieber;

            sauerstoffverbrauch_mit_aussenmission += ((ks.anzahl_menschen - anzahl_personen) * (sauerstoffverbrauch_normal / ks.anzahl_menschen));
        } else{
            if(clearance == "update"){
                aktuell_verfügbarer_sauerstoff -= sauerstoffverbrauch_mit_aussenmission;

                if(starttime < dauer){
                    starttime += (1 * (ks.zeiteinheitsverschieber / 24f));
                } 
                
                if(starttime >= dauer)
                {
                    if(index == 1){
                        rt.insitu = true;
                    } else if(index == 2){
                        rt.waterRecycling = true;
                    } else if(index == 3){
                        rt.comms = true;
                    } else if(index == 4){
                        rt.CO2 = true;
                    } else if(index == 5){
                        rt.elecrolysis = true;
                    } else if(index == 6){
                        rt.reactor = true;
                    } else if(index == 7){
                        rt.solar = true;
                    } else if(index == 8){
                        rt.battery = true;
                    }

                    starttime = 0f;
                    eva_people = 0;

                    total_aussenmissionen++;
                    isAussenmission = false;
                    Debug.Log("EVA completed!");
                }
            }
        }
    }

    public void UpdateOxygenLevel()
    {
        if(isAussenmission){
            Aussenmission(eva_people, aussenmissionsdauer, "update", currentIndex);
        } else{
            //neuer Sauerstoffstand berechnen
            aktuell_verfügbarer_sauerstoff -= sauerstoffverbrauch_normal;
        }
        
        ssp.Add_Produced_Oxygen();

        if(show_oxygenlevel)
        {
            Debug.Log(aktuell_verfügbarer_sauerstoff);
        }

        if(aktuell_verfügbarer_sauerstoff <= 0f) {
            aktuell_verfügbarer_sauerstoff = 0f;
            bd.Death("we ran out of oxygen.");
        } else if(aktuell_verfügbarer_sauerstoff >= ks.max_sauerstoff_kapazität)
        {
            aktuell_verfügbarer_sauerstoff = ks.max_sauerstoff_kapazität;
        }
    }
}
