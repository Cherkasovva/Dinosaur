using UnityEngine;
using System;

public class DestroyPlants : MonoBehaviour
{
    public EventHandler OnDestroyTakeDamage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Sword>())
        {
            OnDestroyTakeDamage?.Invoke(this, EventArgs.Empty);
            Destroy(gameObject);

            if (NavMeshSurfaceManagement.instance != null)
                NavMeshSurfaceManagement.instance.RebakeNavMeshSurface();
        }
    }
}
