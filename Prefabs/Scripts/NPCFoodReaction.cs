using UnityEngine;

public class NPCFoodReaction : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FoodZone"))
        {
            animator.SetBool("isNearFood", true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("FoodZone"))
        {
            animator.SetBool("isNearFood", false);
        }
    }
}

