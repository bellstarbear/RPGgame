using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBarWorld : MonoBehaviour
{
    public Slider hpSlider;
    private Transform cam;

    private void Awake()
    {
        if (Camera.main != null)
            cam = Camera.main.transform;
    }

    private void LateUpdate()
    {
        if (cam == null && Camera.main != null)
            cam = Camera.main.transform;

        if (cam != null)
            transform.forward = cam.forward;
    }

    public void SetHealth(int current, int max)
    {
        if (hpSlider == null) return;
        hpSlider.maxValue = max;
        hpSlider.value = Mathf.Max(0, current);
    }
}