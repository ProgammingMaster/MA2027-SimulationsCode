using UnityEngine;

public class Nahrungsproduktion : MonoBehaviour
{
    Konstanten ks;
    Base_Death bd;
    Nahrungsverbrauch nv;

    public bool show_food_level = false;

    [Header("Read only:")] public float aktuell_verfügbares_essen = 0f;
    float landwirtschaft_produktion = 0f;

    public void StartNP()
    {
        ks = this.GetComponent<Konstanten>();
        bd = this.GetComponent<Base_Death>();
        nv = this.GetComponent<Nahrungsverbrauch>();

        aktuell_verfügbares_essen = ks.ertrag / 12f; //Mit Essen für einen Monat starten

        //Ertrag abhängig von Anbaufläche berechnen
        ks.ertrag = (3200f / 75f) * ks.anbaufläche;

        //Essensproduktion pro Stunde berechnen
        landwirtschaft_produktion = (ks.ertrag / 365f) / 24f;

        //In der Zeit anpassen
        landwirtschaft_produktion *= ks.zeiteinheitsverschieber;
    }

    public void UpdateFood()
    {
        aktuell_verfügbares_essen += landwirtschaft_produktion;
        nv.Subtract_Used_Food();

        if(show_food_level)
        {
            Debug.Log(aktuell_verfügbares_essen);
        }

        if(aktuell_verfügbares_essen <= 0) {
            aktuell_verfügbares_essen = 0;
            bd.Death("we ran out of food.");
        } else if(aktuell_verfügbares_essen >= ks.max_essen_kapazität){
            aktuell_verfügbares_essen = ks.max_essen_kapazität;
        }
    }
}
