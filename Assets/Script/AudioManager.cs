using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//This manage background sound playing
public class AudioManager : MonoBehaviour
{
    [SerializeField]
    private AudioClip introBm;
    [SerializeField]
    private AudioClip ghostNormalBm;
    [SerializeField]
    private AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(PlaySound());
    }

    private IEnumerator PlaySound()
    {
        audioSource.clip = introBm;
        audioSource.Play();

        yield return new WaitForSeconds(3);
        
        audioSource.clip = ghostNormalBm;
        audioSource.loop = true;
        audioSource.Play();
    }
}
