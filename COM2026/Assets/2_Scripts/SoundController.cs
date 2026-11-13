using UnityEngine;

public class SoundController : MonoBehaviour
{
    public AudioClip audioClip;
    private AudioSource audioSource;

    void Awake(){
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.loop = false;
    }
}
