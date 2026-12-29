using System.Collections;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    int maxHealth = 10;
    public int health;
    // private Renderer objectRenderer;
    public Color damagedColor = Color.red;
    // public Color originalColor = Color.white;

    private Renderer[] renderers;
    private Color[] originalColors;

    public GameObject dropPrefab;

    void Start()
    {
        health = maxHealth;
        //objectRenderer = GetComponent<Renderer>();
        //originalColor = objectRenderer.material.color;
        renderers = GetComponentsInChildren<Renderer>();
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            originalColors[i] = renderers[i].material.color;
        }
    }

    public virtual void takeDamage(int damage)
    {
        if(health <= 0)
        {
            return;
        }

        if (health - damage > 0)
        {
            health -= damage;
            StartCoroutine(changeColor());
        }
        else
        {
            health = 0;
            Die();
        }
    }

    protected virtual void Die()
    {
        Instantiate(dropPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private IEnumerator changeColor()
    {
        //    objectRenderer.material.color = damagedColor;
        //    yield return new WaitForSeconds(0.1f);
        //    objectRenderer.material.color = originalColor;
        foreach (Renderer r in renderers)
        {
            r.material.color = damagedColor;
        }

        yield return new WaitForSeconds(0.1f);

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].material.color = originalColors[i];
        }
    }
}
