using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Keys SO_keys;

    void Awake()
    {
        Instance = this;
    }


    void Start()
    {

    }
}
