using UnityEngine;

public class TrapVisual : MonoBehaviour
{
    [SerializeField] private Trap trap; // объект ловушки, для которого будет отображаться визуальный эффект
    [SerializeField] private GameObject trapPoofVFXPrefab; // префаб визуального эффекта ловушки
    void Start()
    {
        trap.OnTrapPoofForAnimation += Trap_OnTrapPoofForAnimation;
    }

    void Update()
    {
        
    }

    private void Trap_OnTrapPoofForAnimation(object sender, System.EventArgs e)
    {
        ShowTrapPoofVFX();
    }

    private void ShowTrapPoofVFX()
    {
        Instantiate(trapPoofVFXPrefab, trap.transform.position, Quaternion.identity);
    }

    private void OnDestroy()
    {
        if (trap != null)
            trap.OnTrapPoofForAnimation -= Trap_OnTrapPoofForAnimation;
    }
}
