using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SliderOfController : MonoBehaviour 
{
    [SerializeField] private Controller controller;

    private Slider slider;

    private void Awake()
    {
        enabled = false;
    }
    public void Init(Controller controller)
    {
        slider = GetComponent<Slider>();
        slider.interactable = false;

        slider.minValue = 0.0f;
        slider.maxValue = controller.MaxValue;
        slider.value = controller.Value;
        controller.ValueChanged += ValueChanged;

        enabled = true;
    }

    private void ValueChanged(object o, ValueChangedEventArgs<float> e)
    {
        slider.value = e.Value;
    }
}
