using System.Collections;
using UnityEngine;

public class EnemyMeleeAttack : EnemyAttack
{
    public float windUp = .3f;
    public float jumpForce = 4f;
    public float upForce = 4f;
    public float hitRadius = 1f;
    public float recovery = .5f;

    bool attacking;

    protected override void Attack()
    {
        if (!attacking)
        {
            StartCoroutine(Lunge());
        }
    }

    IEnumerator Lunge()
    {
        attacking = true;
        EnemyMove movement = GetComponent<EnemyMove>();
        movement.enabled = false;

        Vector3 scale = transform.localScale;
        Vector3 squashed = new Vector3(scale.x, scale.y * 0.7f, scale.z);

        for (float t = 0f; t < 1f; t += Time.deltaTime / windUp)
        {
            transform.localScale = Vector3.Lerp(scale, squashed, t);
            Vector3 look = player.position - transform.position;
            look.y = 0f;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 15f * Time.deltaTime);
            yield return null;
        }

        StartCoroutine(Unsquash(squashed, scale));

        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.linearVelocity = dir.normalized * jumpForce + Vector3.up * upForce;

        bool hasHit = false;
        int normalLayer = gameObject.layer;
        gameObject.layer = LayerMask.NameToLayer("Lunging");
        Collider collider = rb.GetComponent<Collider>();
        Collider playerCollider = player.GetComponentInChildren<Collider>();
        Physics.IgnoreCollision(collider, playerCollider, true);

        for (float t = 0f; t < 0.8f; t += Time.deltaTime)
        {
            if (!hasHit && Vector3.Distance(transform.position, player.position) < hitRadius)
            {
                player.GetComponent<PlayerHealth>().TakeDamage(damage);
                hasHit = true;
            }
            yield return null;
        }

        gameObject.layer = normalLayer;
        rb.linearVelocity = Vector3.zero;
        Physics.IgnoreCollision(collider, playerCollider, false);

        yield return new WaitForSeconds(recovery);
        movement.enabled = true;
        attacking = false;
    }

    IEnumerator Unsquash(Vector3 from, Vector3 to)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.15f)
        {
            transform.localScale = Vector3.Lerp(from, to, t);
            yield return null;
        }
        transform.localScale = to;
    }
}
