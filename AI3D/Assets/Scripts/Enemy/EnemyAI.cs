using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    public EnemyState currentState { get; private set; } = EnemyState.Idle;
    [SerializeField] private float acceleration = 8f;

    //==================================================================
    [Header("Pathfinding")]
    private float elapsedPathTime = 0f;
    private float pathUpdateInterval = 1.0f;

    //==================================================================
    [Header("Target")]
    [SerializeField] private GameObject target;
    private bool isTargetReachable = false;


    //==================================================================
    [Header("Roaming")]
    [SerializeField] private float roamingStoppingDistance = 1f;
    [SerializeField] private float roamingSpeed = 2f;

    //==================================================================
    [Header("Chasing")]
    [SerializeField] private float chasingSpeed = 4f;

    //==================================================================
    [Header("Attack")]
    [SerializeField] private IAttack attackComponent;
    [SerializeField] private float attackDistance = 1f;
    [SerializeField] private float attackCooldown = 1f;
    private float lastAttackTime = 0f;
    private Coroutine attackRoutine;


    [Header("Animations")]
    
    #nullable enable
    [SerializeField] private EnemyAnimation? animationController; 

    #nullable disable

    #region Unity Callbacks

    //==================================================================
    //========================= Eventi Unity ===========================
    //==================================================================


    private void Awake()
    {

        // Components
        if (agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }
        if (animationController == null)
        {
            animationController = GetComponent<EnemyAnimation>();
        }
        if (attackComponent == null)
        {
            attackComponent = GetComponentInChildren<IAttack>();
        }
        agent.acceleration = acceleration;
        // Disable agent until spawned
        agent.enabled = false;

        // Randomize path update interval
        pathUpdateInterval = Random.Range(0.4f, 1f);

        // Subscribe to spawn event
        GameEventsManager.instance.enemyEvents.onEnemySpawn += OnSpawn;
    }

    private void Start()
    {
        // Auto‐find Player if no target assigned
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("EnemyAI: no Player found in scene.");
            }
            else
            {
                target = player;
            }
        }

        // Set target for ranged attack component if it exists
        if (attackComponent.GetWeaponType() == WeaponType.Ranged)
        {
            // If ranged, set target for attack component
            RangedAttack a = (RangedAttack)attackComponent;
            a.SetTarget(target.gameObject);
        }

        if(animationController != null)
            animationController.SetMaxSpeed(chasingSpeed);
    }

    private void Update()
    {
        elapsedPathTime += Time.deltaTime;
    }
    private void FixedUpdate()
    {
        // Only used for throttling NavMesh path updates
        StateMachine();
    }

    private void OnDisable()
    {
        // Unsubscribe event
        GameEventsManager.instance.enemyEvents.onEnemySpawn -= OnSpawn;
    }

    //======================== Fine Eventi Unity =======================

    #endregion

    #region OtherCallbacks
    //==================================================================
    //========================= Altri Eventi ===========================
    //==================================================================

    private void OnSpawn(GameObject enemy, Vector3 spawnPosition, GameObject target, int wave)
    {
        if (enemy != gameObject)
        {
            return;
        }

        if (agent != null)
        {
            agent.enabled = true;
            agent.Warp(spawnPosition);
        }

        this.target = target;

        attackComponent.SetDamage(wave);

        gameObject.SetActive(true);
    }

    //======================= Fine Altri Eventi ========================
    #endregion




    #region State Machine

    //==================================================================
    //==================================================================
    //==================================================================

    /// <summary>
    /// Determines and executes the current state based on target distance and reachability.
    /// </summary>
    private void StateMachine()
    {
        if (elapsedPathTime < pathUpdateInterval)
        {
            // Skip this update if not enough time has passed
            return;
        }
        elapsedPathTime = 0.0f;

        isTargetReachable = CheckTargetReachable();
        if (isTargetReachable)
        {
            // If the target is reachable, switch to chasing
            currentState = EnemyState.Chasing;
        }
        else
        {
            // If the target is not reachable, switch to roaming
            currentState = EnemyState.Roaming;
        }


        switch (currentState)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.Roaming:
                Roaming();
                break;
            case EnemyState.Chasing:
                Chasing();
                break;
            case EnemyState.Attacking:
                break;
        }
    }

    //==================================================================
    //==================================================================
    //==================================================================

    private void Idle()
    {
        agent.isStopped = true;
        agent.ResetPath();
        agent.speed = 0f;

        currentState = EnemyState.Roaming;
    }

    private void Roaming()
    {
        // If already roaming, check if we need to update the path
        if (currentState == EnemyState.Roaming && agent.hasPath)
        {
            if (!(agent.remainingDistance <= roamingStoppingDistance))
            {
                return;
            }
        }

        // Stop any ongoing attack loop
        StopAttackRoutine();

        // Force immediate selection of roaming target
        elapsedPathTime = pathUpdateInterval;
        // If not roaming, or reached the current path, select a new random position
        Vector3 randomPosition;
        NavMeshPath navMeshPath = new NavMeshPath();
        do
        {
            randomPosition = NavmeshRandomLocation.GetRandomPointOnMesh();
            agent.CalculatePath(randomPosition, navMeshPath);
        } while (navMeshPath.status != NavMeshPathStatus.PathComplete);

        agent.speed = roamingSpeed;
        agent.isStopped = false;
        agent.SetPath(navMeshPath);
    }



    private void Chasing()
    {
        Attack();
        if (currentState == EnemyState.Attacking)
        {
            // If already attacking, do not chase
            return;
        }

        StopAttackRoutine();

        agent.speed = chasingSpeed;
        agent.isStopped = false;
        agent.SetDestination(target.transform.position);
    }


    private void Attack()
    {
        if (Vector3.Distance(transform.position, target.transform.position) > attackDistance || !IsTargetVisible())
        {
            return;
        }
        currentState = EnemyState.Attacking;
        
        StopAttackRoutine();

        agent.isStopped = true;

        // Begin the attack‐cooldown loop
        attackRoutine = StartCoroutine(AttackLoop());
    }

    private bool IsTargetVisible()
    {
        if (target == null)
        {
            return false;
        }

        Vector3 directionToTarget = target.transform.position - transform.position;
        RaycastHit hit;
        if (Physics.Raycast(transform.position, directionToTarget.normalized, out hit, attackDistance, ~LayerMask.GetMask("Enemy")))
        {
            // If we hit the target directly, it's visible
            return hit.collider.gameObject == target;
        }
        return false;
    }

    #endregion


    #region Attack Loop Coroutine

    /// <summary>
    /// Repeatedly fires Attack() and the Attack animation trigger on cooldown,
    /// stops and returns to Chasing when the player leaves attackDistance.
    /// </summary>
    private IEnumerator AttackLoop()
    {
        while (currentState == EnemyState.Attacking)
        {
            float dist = Vector3.Distance(transform.position, target.transform.position);

            // Exit to chase if out of range
            if (dist > attackDistance || !isTargetReachable)
            {
                agent.isStopped = false;
                agent.ResetPath();
                StopAttackRoutine();
                yield break;
            }

            // Fire attack & animation when cooldown elapsed
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                lastAttackTime = Time.time;
                attackComponent.Attack();
            }

            yield return null;
        }
    }

    /// <summary>
    /// Safely stops the attack coroutine if running.
    /// </summary>
    private void StopAttackRoutine()
    {
        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }
    }

    #endregion


    #region Helpers

    /// <summary>
    /// Checks if a path to target is complete (i.e. reachable).
    /// </summary>
    private bool CheckTargetReachable()
    {
        if (target == null)
        {
            return false;
        }
        NavMeshPath path = new NavMeshPath();
        agent.CalculatePath(target.transform.position, path);
        return path.status == NavMeshPathStatus.PathComplete;
    }

    /// <summary>
    /// Sets a new target for the enemy to chase.
    /// This is used for healers to find other enemies to heal.
    /// </summary>
    public void SetTarget(GameObject newTarget)
    {
        if (attackComponent.GetWeaponType() == WeaponType.Heal)
        {
            target = newTarget;
        }
    }

    #endregion

}