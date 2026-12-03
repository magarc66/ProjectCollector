using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayPickupSound()
    {
        if (audioSource != null)
        {
            audioSource.PlayOneShot(audioSource.clip);
            
        }
    }
}
