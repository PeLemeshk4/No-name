using UnityEngine;

public class BoxInitializer : Initializer
{
    [Header("AutoAdd")]
    [SerializeField] private HealthController healthController;
    [SerializeField] private AttackHandler attackHandler;
    [SerializeField] private Box box;

    private DamageHandler damageHandler;

    public override void Init(CMSEntity model)
    {
        healthController = GetComponent<HealthController>();
        attackHandler = GetComponent<AttackHandler>();
        box = GetComponent<Box>();

        healthController.Init(model.Get<TagHealth>());
        damageHandler = new DamageHandler(healthController);
        attackHandler.Init(damageHandler); 

        box.Init(healthController);
    }
}
