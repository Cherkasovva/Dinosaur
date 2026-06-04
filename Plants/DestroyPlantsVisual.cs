using UnityEngine;

public class DestroyPlantsVisual : MonoBehaviour
{
    [SerializeField] private DestroyPlants destroyPlants; // объект, которые уничтожается 
    [SerializeField] private GameObject bushDeathVFXPrefab; // префаб визуального эффекта смерти куста

    private void Start()
    {
        destroyPlants.OnDestroyTakeDamage += DestroyPlant_OnDestroyTakeDamage;
    }

    /// <summary>
    /// Визуальный эффект при уничтожении куста. 
    /// Вызывается при событии OnDestroyTakeDamage, которое происходит при уничтожении куста.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void DestroyPlant_OnDestroyTakeDamage(object sender, System.EventArgs e)
    {
        ShowDeathVFX();
    }

    private void ShowDeathVFX()
    {
       Instantiate(bushDeathVFXPrefab, destroyPlants.transform.position, Quaternion.identity);
    }

    private void OnDestroy()
    {
        
        if (destroyPlants != null)
            destroyPlants.OnDestroyTakeDamage -= DestroyPlant_OnDestroyTakeDamage;
    }
}
