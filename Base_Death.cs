using UnityEngine;
using UnityEditor;

public class Base_Death : MonoBehaviour
{
    DayCounter dc;
    Stromverbrauch sv;
    Wasserverbrauch wv;
    Sauerstoffverbrauch ssv;
    Kohlenstoffdioxidproduktion kdp;
    Nahrungsproduktion np;

    public bool dead = false;

    public void StartBaseDeath()
    {
        dc = this.GetComponent<DayCounter>();
        sv = this.GetComponent<Stromverbrauch>();
        wv = this.GetComponent<Wasserverbrauch>();
        ssv = this.GetComponent<Sauerstoffverbrauch>();
        kdp = this.GetComponent<Kohlenstoffdioxidproduktion>();
        np = this.GetComponent<Nahrungsproduktion>();
    }

    public void Death(string warum_gestorben)
    {
        //Deactivate all the scripts
        dc.enabled = false;
        sv.enabled = false;
        wv.enabled = false;
        ssv.enabled = false;
        kdp.enabled = false;
        np.enabled = false;

        dead = true;

        Debug.Log($"All the humans died and the base is not habitable anymore because {warum_gestorben}");
        Debug.Log($"Total amout of EVA's: {ssv.total_aussenmissionen}");
        Debug.Log($"The base survived {dc.dayCounter} days.");

        //Get out of play mode
        UnityEditor.EditorApplication.isPlaying = false;
    }
}
