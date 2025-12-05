using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private Animator anim;

    public GameObject firePrefab;

    public float fireCooldown = 5f;
    private bool canCastFire = true;

    void Start()
    {
        anim = GetComponent<Animator>();
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {   
            anim.SetTrigger("attack");
        }

        if (Input.GetKeyDown(KeyCode.Q) && canCastFire)
        {
            SummonFire();
        }
    }

    void SummonFire()
    {
        Vector3 pos = transform.position;

        float offset = 1f;
        if (transform.localScale.x < 0) 
            pos.x -= offset; 
        else 
            pos.x += offset;

        Instantiate(firePrefab, pos, Quaternion.identity);

        StartCoroutine(FireCooldownRoutine());
    }

    private System.Collections.IEnumerator FireCooldownRoutine()
    {
        canCastFire = false;
        yield return new WaitForSeconds(fireCooldown);
        canCastFire = true;
    }
}
