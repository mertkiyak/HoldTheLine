namespace Character
{
    using System.Collections;
    using UnityEngine;

    public class PlayerAttack : MonoBehaviour
    {
        [Header("Attack Settings")]
        [SerializeField] private float attackRadius = 5f;
        [SerializeField] private int attackDamage = 20;
        [SerializeField] private int maxEnemiesInRange = 10;
        [SerializeField] private float attackAnimationDuration = 0.8f;

        private Collider[] hitColliders;
        private PlayerController playerController;
        private bool isAttacking;

        private void Start()
        {
            hitColliders = new Collider[maxEnemiesInRange];
            playerController = GetComponent<PlayerController>();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space) && !isAttacking)
            {
                StartCoroutine(AttackRoutine());
            }
        }

        private IEnumerator AttackRoutine()
        {
            isAttacking = true;
            playerController.SetAttacking(true);
            playerController.ChangeAnimationState("MeleeAttack");

            PerformAreaAttack();

            yield return new WaitForSeconds(attackAnimationDuration);

            playerController.SetAttacking(false);
            playerController.ChangeAnimationState("Idle");
            isAttacking = false;
        }

        private void PerformAreaAttack()
        {
            int hitCount = Physics.OverlapSphereNonAlloc(transform.position, attackRadius, hitColliders);

            for (int i = 0; i < hitCount; i++)
            {
                if (hitColliders[i].TryGetComponent(out Enemy.Enemy enemyScript))
                {
                    enemyScript.TakeDamage(attackDamage);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRadius);
        }
    }
}