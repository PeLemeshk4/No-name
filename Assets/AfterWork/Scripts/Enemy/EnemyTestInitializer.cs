using UnityEngine;

public class EnemyTestInitializer : Initializer
{
    [Header("AutoAdd")]
    [SerializeField] private HealthController healthController;
    [SerializeField] private AttackHandler attackHandler;
    [SerializeField] private EnemyTest enemyTest;

    private DamageHandler damageHandler;
    public DamageHandler DamageHandler { get { return damageHandler; } }

    public override void Init(CMSEntity model)
    {
        healthController = GetComponent<HealthController>();
        attackHandler = GetComponent<AttackHandler>();
        enemyTest = GetComponent<EnemyTest>();

        healthController.Init(model.Get<TagHealth>());
        damageHandler = new DamageHandler(healthController);
        attackHandler.Init(damageHandler);
        enemyTest.Init(healthController);
    }
}
