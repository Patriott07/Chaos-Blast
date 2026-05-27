using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource dialog, music, rain, storm, slide, juice_splash, pop, correct, wrong, walk, interact, pupuk, reward;
    public static AudioManager Instance;
    void Awake(){
        Instance = this;
    }
    void Start()
    {
        walk.Stop();
        walk.Play();
        walk.Pause();

        rain.Stop();
        rain.Play();
        rain.Pause();
    }
}
