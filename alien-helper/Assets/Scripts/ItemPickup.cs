using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public int itemCount;
    public InventoryManager inventoryManager;

    public float magnetRange = 4f;
    public float flySpeed = 12f;
    public float bobHeight = .05f;
    public float bobSpeed = 3f;

    private Transform player;
    private Vector3 startPos;
    private bool flying;

    private void Start()
    {
        inventoryManager = GameObject.FindWithTag("InventoryManager").GetComponent<InventoryManager>();
        player = GameObject.FindWithTag("Player").transform;
        startPos = transform.position;
    }

    private void Update()
    {
        if (!flying && Vector3.Distance(transform.position, player.position) < magnetRange)
        {
            flying = true;
        }

        if (flying)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, flySpeed * Time.deltaTime);
        }
        else
        {
            transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            inventoryManager.collectItem();
            Destroy(gameObject);
        }
    }
}
