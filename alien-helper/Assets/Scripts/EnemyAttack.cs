using UnityEngine;

public abstract class EnemyAttack : MonoBehaviour
{

    public float range = 2f;
    public float cooldown = 1f;
    public int damage = 10;

    protected Transform player;
    private float readyTime;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if(Time.time < readyTime)
        {
            return;
        }

        if (Vector3.Distance(transform.position, player.position) > range)
        {
            return;
        }

        readyTime = Time.time + cooldown;
        Attack();
    }

    protected abstract void Attack();

}
