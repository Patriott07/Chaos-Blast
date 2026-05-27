using System.Collections;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    public GameObject Rain, Apple_part, Fert_part, Key_part, Spark_part, Dust_part;
    public static ParticleManager Instance;

    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        Fert_part.SetActive(false);
    }

    public IEnumerator ShowFertForXSecond(float d = 0.4f)
    {
        Fert_part.SetActive(true);
        yield return new WaitForSeconds(d);
        Fert_part.SetActive(false);
    }
}
