using UnityEngine;
using System.Collections.Generic;

public class MeleeAttack : MonoBehaviour, IAttack, IDamage
{
    [SerializeField] private Collider weaponCollider;
    [SerializeField] private float damagePerWave = 2.0f; // Damage increase per wave
    private float weaponDamage = 10.0f;

    public float colliderActiveTime = 0.3f; // Duration the collider stays enabled
    
    [Header("Animations")]
    [SerializeField] private EnemyAnimation animationController;
    private void Awake()
    {
        if (weaponCollider == null)
        {
            weaponCollider = GetComponent<Collider>();
        }
        if (animationController == null)
        {
            animationController = GetComponentInParent<EnemyAnimation>();
            if (animationController == null)
            {
                Debug.LogError("EnemyAnimation component is not found on the GameObject.");
            }
        }
        weaponCollider.enabled = false; // Ensure the collider is disabled at start
    }   
    ////////////////////////////////////////////////////////////////////
    /////////////////// IAttack Interface Implementation ///////////////
    ////////////////////////////////////////////////////////////////////
    public void Attack()
    {
        weaponCollider.enabled = true;
        animationController.AttackAnimation();
        StartCoroutine(DisableColliderAfterTime());
    }
    public void SetDamage(int wave)
    {
        weaponDamage = damagePerWave * wave;
    }
    public WeaponType GetWeaponType()
    {
        return WeaponType.Melee;
    }   

    ////////////////////////////////////////////////////////////////////
    /////////////////// IDamage Interface Implementation ///////////////
    ////////////////////////////////////////////////////////////////////

    public float OutputDamage()
    {
        return weaponDamage;
    }

    ////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////
    private System.Collections.IEnumerator DisableColliderAfterTime()
    {
        yield return new WaitForSeconds(colliderActiveTime);
        weaponCollider.enabled = false;
    }
}
