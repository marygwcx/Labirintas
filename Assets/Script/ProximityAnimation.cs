using UnityEngine;

public class ProximityAnimation : MonoBehaviour
{
    public Animator animator;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetTrigger("Activate");
            GetComponent<Collider>().enabled = false;
        }
    }
}