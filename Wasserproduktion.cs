using UnityEngine;

public class Wasserproduktion : MonoBehaviour
{
    Konstanten ks;
    Wasserverbrauch wv;
    Stromverbrauch sv;

    [Header("Read only: ")] 
    public float recycled_water = 0f;
    public float insitu_water = 0f;

    public bool isWaterRecyclingBroken = false;
    public bool isInsituBroken = false;

    public void StartWP()
    {
        ks = this.GetComponent<Konstanten>();
        wv = this.GetComponent<Wasserverbrauch>();
        sv = this.GetComponent<Stromverbrauch>();

        //Sicherstellen, dass der Breitengrad positiv ist (zwischen 0 und 90)
        ks.breitengrad = Mathf.Abs(ks.breitengrad);

        //Wassergewinn aus dem Boden berechnen
        insitu_water = ks.max_regolith * ks.Water_per_kg; //L pro Stunde

        //Wasserproduktionsmodule in der Zeit anpassen
        insitu_water *= ks.zeiteinheitsverschieber;
    }

    public void Add_Produced_Water()
    {
        //Wiederverdendbares Wasser berechnen
        if(isWaterRecyclingBroken){
            recycled_water = 0f;
            sv.wasserrecycler_verbrauchswert_strom = 0f;
        } else{
            recycled_water = wv.totaler_wasserverbrauch * ks.effizienz_wasserrecycling;

            //Stromverbrauch Wasserrecycler bestimmen
            sv.wasserrecycler_verbrauchswert_strom = ks.stromverbrauch_wasserrecycler * ks.zeiteinheitsverschieber;
        }
        
        //Wiederverdendbares und insitu generiertes Wasser zum aktuellen Wasser hinzufügen.
        wv.aktuell_verfügbares_wasser += recycled_water;

        if(!isInsituBroken)
        {
            wv.aktuell_verfügbares_wasser += insitu_water;
        }
    }
}
