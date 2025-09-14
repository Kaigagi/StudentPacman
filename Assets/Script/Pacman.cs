using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/***
 * Decide Pacman behaviour and starting position
 */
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
    
    //Expose this method for Tweener to active animation
    public void RunAnimation(int index)
    {
        //Animation run according to similar index of tween list
        //0 - Up
        //1 - Left
        //2 - Down
        //3 - Right
        animator.SetInteger(Direction, index);
        
        //Play Pacman move sound
        audioSource.resource = pacMove;
        audioSource.Play();
    }
}
