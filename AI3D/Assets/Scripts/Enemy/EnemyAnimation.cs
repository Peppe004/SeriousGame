using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimation : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [Header("Animations")]
    [SerializeField] private Animator animator;
    [SerializeField] AnimationClip attackAnimation;
    private float maxSpeed = 1f; // Maximum speed for normalization
    private float velocityZ = 0f;
    private float velocityX = 0f;
    bool isAttacking = false;

    #region Unity Callbacks

    private void Awake()
    {
        if (agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        if( attackAnimation == null)
        {
            Debug.LogError("Attack animation clip is not assigned in the inspector.");
        }
    }

    void Update()
    {
        if (agent != null && agent.speed > 0)
        {
            // Transform world velocity into local space
            Vector3 localVelocity = agent.transform.InverseTransformDirection(agent.velocity);
            velocityZ = localVelocity.z / maxSpeed;
            velocityX = localVelocity.x / maxSpeed;
        }

        animator.SetFloat("VelocityZ", velocityZ);
        animator.SetFloat("VelocityX", velocityX);
        //Debug.Log($"VelocityZ: {animator.GetFloat("VelocityZ")}, VelocityX: {animator.GetFloat("VelocityX")}");
    }
    #endregion

    public void SetMaxSpeed(float maxSpeed)
    {
        if (maxSpeed <= 0)
        {
            Debug.LogWarning("Max speed must be greater than zero.");
            return;
        }
        this.maxSpeed = maxSpeed;
    }
    
    public void AttackAnimation(GameObject weapon = null)
    {
        if (isAttacking)
        {
            return; // Prevent re-triggering the attack animation if already attacking
        }

        isAttacking = true;
        animator.SetTrigger("Attack");
        animator.SetLayerWeight(1, 1f); // Ensure the attack layer is active // 1 is the attack layer index

        if (weapon != null)
        {
            weapon.SetActive(true); // Activate the weapon before the attack animation
        }

        StartCoroutine(WaitForAnimation(animator, attackAnimation, () =>
        {
            isAttacking = false;
            if (weapon != null)
            {
                isAttacking = false; // Reset the attacking state
                weapon.SetActive(false); // Deactivate the weapon after the attack animation
                animator.SetLayerWeight(1, 0f); // Reset the attack layer weight
            }
        }));
    }

    private static IEnumerator WaitForAnimation(Animator animator, AnimationClip animation, Action action = null)
    {
        //Debug.Log("Animation Start: " + Time.time);
        // Wait until the animator is done transitioning to the target state
        while (!animator.GetCurrentAnimatorStateInfo(1).IsName(animation.name) 
            && animator.GetCurrentAnimatorStateInfo(1).normalizedTime > 1.0f)
        {
            yield return null;
        }

        //Debug.Log("Animation duration : " + animator.GetCurrentAnimatorStateInfo(0).length + "\nAnimation name:" + animationName);
        // Wait for the animation to complete
        yield return new WaitForSeconds(animation.length);
        //Debug.Log("Animation Finish: " + Time.time);
        // Invoke the action
        action?.Invoke();
    }
}
