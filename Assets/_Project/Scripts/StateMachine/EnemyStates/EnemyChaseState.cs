using UnityEngine;
using UnityEngine.AI;

namespace Platformer
{
    public class EnemyChaseState : EnemyBaseState
    {
        public EnemyChaseState(Enemy me, PlayerController player, NavMeshAgent agent) : base(me, player, agent) { }

        public override void FixedUpdate()
        {
            anim.CrossFade(LocomotionHash, 0.1f);
            agent.SetDestination(player.transform.position);
        }
    }
}
