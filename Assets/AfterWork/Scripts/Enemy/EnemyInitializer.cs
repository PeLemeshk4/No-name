using Unity.VisualScripting;
using UnityEngine;

public class EnemyInitializer : Initializer
{
    [Header("AutoAdd")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private MoveAbility moveAbility;
    [SerializeField] private LookAbility lookAbility;
    [SerializeField] private ActiveWeapon activeWeapon;
    [SerializeField] private HealthController healthController;
    [SerializeField] private AttackHandler attackHandler;
    [SerializeField] private EnemyAI enemyAI;

    [Header("NotAutoAdd")]
    [SerializeField] private DetectorPlayerInCircle detector;

    private DamageHandler damageHandler;
    public DamageHandler DamageHandler { get {  return damageHandler; } }

    public override void Init(CMSEntity model)
    {
        rb = GetComponent<Rigidbody2D>();
        moveAbility = GetComponent<MoveAbility>();
        healthController = GetComponent<HealthController>();
        attackHandler = GetComponent<AttackHandler>();
        activeWeapon = GetComponent<ActiveWeapon>();
        lookAbility = GetComponent<LookAbility>();
        enemyAI = GetComponent<EnemyAI>();

        moveAbility.Init(model.Get<TagSpeed>());
        activeWeapon.Init(CMS.Get<CMSEntity>(model.Get<TagWeapon>().Weapon.GetId()));
        healthController.Init(model.Get<TagHealth>());
        damageHandler = new DamageHandler(healthController);
        attackHandler.Init(damageHandler);
        enemyAI.Init();
    }
}
