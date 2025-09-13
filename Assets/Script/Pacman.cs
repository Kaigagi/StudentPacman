using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pacman : MonoBehaviour
{
    private static readonly int Direction = Animator.StringToHash("Direction");
    public Vector3 startPosition;
    private Animator animator;
    private AudioSource audioSource;
    
    [SerializeField] AudioManager audioManager;
    [SerializeField] private AudioClip pacMove;

    // Start is called before the first frame update
    void Start()
    {
        transform.position = startPosition;
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    public void RunAnimation(int index)
    {
        animator.SetInteger(Direction, index);
        audioSource.resource = pacMove;
        audioSource.Play();
    }
}
