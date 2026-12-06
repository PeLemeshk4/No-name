using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private TagPlayer tagPlayer;

    private PlayerInputs playerInputs;

    private MoveAbility moveAbility;
    private JumpAbility jumpAbility;
    private TimeSlowAbility timeSlowAbility;
    private DashAbility dashAbility;
    private ActiveWeapon activeWeapon;
    private AttackAbility attackAbility;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    [SerializeField] private CircleTimer circleTimer;
    [SerializeField] private GameObject look;

    private StateManager sM;

    // Parameters
    private const float quickActionTime = 0.15f;
    private const float bufferTime = 0.2f;

    // Variables
    private float moveDirection = 0;
    private float characterDirection = 1;
    private Vector2 lookDirection = Vector2.zero;
    private bool aiming = false;
    private float aimmingTime = 0.0f;
    private bool wantJump = false;
    private float currentBufferTime = 0;
    private bool wantAiming = false;
    private bool willDash = false;
    private bool wantDash = false;
    private Vector2 dashDirection = Vector2.zero;
    private bool willAttack = false;
    private bool wantAttack = false;
    private Vector2 attackDirection = Vector2.zero;
    private bool wantStealth = false;

    public float AimingTime
    {
        get
        {
            return tagPlayer.AimingTime;
        }
    }

    private void Awake()
    {
        enabled = false;
    }
    public void Init(TagPlayer tagPlayer, AttackAbility attackAbility, StateManager stateManager)
    {
        this.tagPlayer = tagPlayer;

        playerInputs = new PlayerInputs();
        playerInputs.Game.Enable();
        playerInputs.Game.Jump.started += OnJump;
        playerInputs.Game.Dash.started += OnDashStarted;
        playerInputs.Game.Dash.canceled += OnDashCanceled;
        playerInputs.Game.Attack.started += OnAttackStarted;
        playerInputs.Game.Attack.canceled += OnAttackCanceled;
        playerInputs.Game.Stealth.started += OnStealthStarted;
        playerInputs.Game.Stealth.canceled += OnStealthCanceled;

        moveAbility = GetComponent<MoveAbility>();
        jumpAbility = GetComponent<JumpAbility>();
        timeSlowAbility = GetComponent<TimeSlowAbility>();
        dashAbility = GetComponent<DashAbility>();
        activeWeapon = GetComponent<ActiveWeapon>();
        this.attackAbility = attackAbility;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        sM = stateManager;

        circleTimer.timerEnded += TimerEnd;

        sM.AddBlockedState(States.Dash, () => dashAbility.IsDash);
        sM.AddBlockedState(States.Attack, () => activeWeapon.Weapon.IsAttacking);        

        enabled = true;
    }
    private void OnDestroy()
    {
        playerInputs.Game.Disable();
        playerInputs.Game.Jump.started -= OnJump;
        playerInputs.Game.Dash.started -= OnDashStarted;
        playerInputs.Game.Dash.canceled -= OnDashCanceled;
        playerInputs.Game.Attack.started -= OnAttackStarted;
        playerInputs.Game.Attack.canceled -= OnAttackCanceled;
        playerInputs.Game.Stealth.started -= OnStealthStarted;
        playerInputs.Game.Stealth.canceled -= OnStealthCanceled;
        playerInputs.Dispose();
    }

    private void Update()
    {
        SetLookDirection();

        if (willDash)
        {
            if (sM.IsStateLocked() && sM.CurrentState != States.Dash)
            {
                wantDash = false;
                willDash = false;
                wantAiming = false;

                if (aiming) circleTimer.StopTimer();

                return;
            }

            if (wantDash)
            {
                sM.SetState(States.Dash);

                dashAbility.Dash(dashDirection, 0.5f + 0.5f * circleTimer.CompletePercent);

                wantDash = false;
                willDash = false;
                wantAiming = false;

                if (aiming) circleTimer.StopTimer();

                return;
            }
            else if (wantAiming)
            {
                StartAiming();
                wantAiming = false;
            }
        }

        if (willAttack)
        {
            if (sM.IsStateLocked())
            {
                wantAttack = false;
                willAttack = false;
                wantAiming = false;

                if (aiming) circleTimer.StopTimer();

                return;
            }

            if (wantAttack)
            {
                sM.SetState(States.Attack);

                if (aiming)
                {
                    attackAbility.Attack(activeWeapon.Weapon, attackDirection);
                }
                else
                {
                    attackAbility.Attack(activeWeapon.Weapon, new Vector2(characterDirection, 0));
                }

                wantAttack = false;
                willAttack = false;
                wantAiming = false;

                if (aiming) circleTimer.StopTimer();

                moveAbility.Direction = 0;

                return;

            }
            else if (wantAiming)
            {
                if (aimmingTime < quickActionTime)
                {
                    aimmingTime += Time.deltaTime;
                }
                else
                {
                    StartAiming();
                    wantAiming = false;
                }
            }
        }

        if (sM.IsStateLocked()) return;

        // Определение состояния игрока
        if (!jumpAbility.NotOnGround)
        {
            if (Mathf.Abs(rb.linearVelocityX) > 0.1)
            {
                if (wantStealth) sM.SetState(States.StealthRun);
                else sM.SetState(States.Run);
            }
            else if (wantStealth) sM.SetState(States.Stealth);
            else sM.SetState(States.Idle);
        }
        else if (rb.linearVelocityY > 0) sM.SetState(States.Jump);
        else if (rb.linearVelocityY < 0) sM.SetState(States.Fall);

        moveDirection = playerInputs.Game.Move.ReadValue<float>();
        moveAbility.Direction = moveDirection;
        characterDirection = moveDirection != 0 ? moveDirection : characterDirection;

        // Буферизация прыжка
        if (wantJump)
        {
            if (currentBufferTime <= bufferTime)
            {
                if (jumpAbility.Jump(dashAbility.IsBounce))
                {
                    wantJump = false;
                }
                else
                {
                    currentBufferTime += Time.deltaTime;
                }   
            }
            else
            {
                wantJump = false;
            }
        }

        // Поворот спрайта от направления
        if (aiming)
        {
            if (Mathf.Abs(lookDirection.x) > 0)
            {
                sr.flipX = lookDirection.x < 0;
                characterDirection = sr.flipX ? -1 : 1;
            }
        }
        else
        {
            sr.flipX = characterDirection < 0;
        }  
    }

    private void SetLookDirection()
    {
        Vector2 deltaMouse = Mouse.current.delta.ReadValue();
        if (!(deltaMouse == Vector2.zero || deltaMouse.magnitude <= 5.0f))
        {
            lookDirection = deltaMouse.normalized;
            float newZ = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg - 90.0f;
            look.transform.eulerAngles = new Vector3(0, 0, newZ);
        }
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        wantJump = true;
        currentBufferTime = 0.0f;
    }

    private void OnDashStarted(InputAction.CallbackContext context)
    {
        if (wantAiming || aiming) return;

        wantAiming = true;
        willDash = true;
    }

    private void OnDashCanceled(InputAction.CallbackContext context)
    {
        if (!willDash) return;

        wantDash = true;
        dashDirection = lookDirection;
    }

    private void OnAttackStarted(InputAction.CallbackContext context)
    {
        if (wantAiming || aiming) return;

        wantAiming = true;
        willAttack = true;
        aimmingTime = 0.0f;
    }

    private void OnAttackCanceled(InputAction.CallbackContext context)
    {
        if (!willAttack) return;

        wantAttack = true;
        attackDirection = lookDirection;
    }

    private void StartAiming()
    {
        aiming = true;
        timeSlowAbility.IsActive = true;

        look.SetActive(true);
        circleTimer.StartTimer(AimingTime);
    }

    private void OnStealthStarted(InputAction.CallbackContext context)
    {
        wantStealth = true;
    }

    private void OnStealthCanceled(InputAction.CallbackContext context)
    {
        wantStealth = false;
    }

    private void TimerEnd(object o, EventArgs e)
    {
        aiming = false;
        timeSlowAbility.IsActive = false;

        look.SetActive(false);    

        if (willDash)
        {
            wantDash = true;
            dashDirection = lookDirection;
        }
        else if (willAttack)
        {
            wantAttack = true;
            attackDirection = lookDirection;
        }
    }
}
