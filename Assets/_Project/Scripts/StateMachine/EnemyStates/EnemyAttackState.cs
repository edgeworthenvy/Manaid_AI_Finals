using UnityEngine;
using UnityEngine.AI;
using Utilities;

namespace Platformer
{
    public class EnemyAttackState : EnemyBaseState
    {
        CountdownTimer _cdTimer;
        CountdownTimer _attackTimer;

        public EnemyAttackState(Enemy me, PlayerController player, NavMeshAgent agent, CountdownTimer cdTm) : base(me, player, agent) {
            _cdTimer = cdTm;
            _attackTimer = new CountdownTimer(1.5f);
        }

        public override void OnEnter()
        {

            _attackTimer.OnTimerStart += Attack;
            _attackTimer.OnTimerStop += Reset;

            _attackTimer.Start();
        }

        public override void OnExit()
        {
            _attackTimer.OnTimerStart -= Attack;
            _attackTimer.OnTimerStop -= Reset;
            _attackTimer.Stop();
        }

        void Attack()
        {
            anim.CrossFade(AttackHash, 0.1f);
            var transform = agent.transform;

            // copied from PlayerController
            Vector3 attackPos = transform.position + transform.forward;
            Collider[] hits = Physics.OverlapSphere(attackPos, 1);

            foreach (var enemy in hits)
            {
                if (enemy.CompareTag("Player"))
                {
                    enemy.GetComponent<Health>().TakeDamage(10);
                }
            }
            _cdTimer.Start();
        }

        void Reset()
        {
            _attackTimer.Start();
        }
    }
}
