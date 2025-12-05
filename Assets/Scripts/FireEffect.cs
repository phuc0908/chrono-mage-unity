using UnityEngine;

public class FireEffect : MonoBehaviour
{
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();

        float length = anim.GetCurrentAnimatorStateInfo(0).length;

        Destroy(gameObject, length*2);
    }

    
}
