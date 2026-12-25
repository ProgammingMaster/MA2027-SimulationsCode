using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class Umweltbedingungen : MonoBehaviour
{
    Konstanten ks;

    public GameObject sun;

    [Header("Read only:")] public bool isAboveTerrain = false;

    public Vector3 N;

    public float temperature = 0f;
    float equilibriumTemp = 0f;
    float dt = 0f;
    float sunlight = 0f;

    public void StartUmwelt()
    {
        ks = this.GetComponent<Konstanten>();

        sun.transform.rotation = Quaternion.Euler(0f, 0f, ks.breitengrad);
    }

    public void MoveSun()
    {     
        sun.transform.Rotate((180f / ((ks.mondUmlaufzeit / 2f) / (ks.zeiteinheitsverschieber / 24f))), 0f, 0f, Space.Self);
    }

    public void TerrainCheck()
    {
        N = sun.transform.eulerAngles;

        if(ks.isInCrater){
            if(Mathf.Tan(N.x * Mathf.Deg2Rad) * ks.kraterrand_entfernung > ks.kraterrand_höhe){
                isAboveTerrain = true;
            } else{
                isAboveTerrain = false;
            }
        } else{
            if(N.x > 0f && N.x < 90f){
                isAboveTerrain = true;
            } else{
                isAboveTerrain = false;
            }
        }
    }

    public void CalculateTemperature()//Formel von ChatGPT
    {
        if(isAboveTerrain){
            sunlight = Mathf.Max(0f, Mathf.Sin(N.x * Mathf.Deg2Rad));
        } else{
            sunlight = 0f;
        }

        equilibriumTemp = Mathf.Max(ks.minimumTemp, 
            Mathf.Pow(
            ((ks.solarIntensity * 1000f) * (1f - ks.surfaceAlbedo) * sunlight) 
            / 
            (ks.emissivity * ks.stefanBoltzmannKonstante)
            , 0.25f));

        dt = ks.zeiteinheitsverschieber * 3600;

        temperature += (equilibriumTemp - temperature) * (1f - Mathf.Exp(-ks.tempAdjust * dt));
    }
}
