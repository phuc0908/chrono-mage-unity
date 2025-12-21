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

    [SerializeField] private int damage = 50;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }
}
