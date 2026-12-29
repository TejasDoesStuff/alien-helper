using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyMove : MonoBehaviour
{
    public float wanderSpeed = 2f;
    public float chaseSpeed = 5f;
    private float currentSpeed;
    public float changeDirection = 3f;
    public float stopDistance = 1.5f;

    private float timer;

    private Transform player;

    public bool shouldFollow;
    private Quaternion targetRotation;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        PickNewDirection();
    }

    void Update()
    {
        bool move = true;

        if (shouldFollow && player)
        {
            Vector3 directionToPlayer = (player.position - transform.position);
            directionToPlayer.y = 0f;

            if (directionToPlayer.sqrMagnitude > stopDistance)
            {
                targetRotation = Quaternion.LookRotation(directionToPlayer);
            }

            currentSpeed = chaseSpeed;
            move = directionToPlayer.magnitude > stopDistance;
        }
        else
        {
            timer += Time.deltaTime;
            if (timer >= changeDirection)
            {
                currentSpeed = wanderSpeed;
                PickNewDirection();
                timer = 0f;
            }
        }

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);

        if (move)
        {
            transform.position += transform.forward * currentSpeed * Time.deltaTime;
        }
    }

    public void setShouldFollow(bool sf)
    {
        shouldFollow = sf;
    }

    void PickNewDirection()
    {
        float angle = Random.Range(0f, 360f);
        targetRotation = Quaternion.Euler(0f, angle, 0f);
    }
}
