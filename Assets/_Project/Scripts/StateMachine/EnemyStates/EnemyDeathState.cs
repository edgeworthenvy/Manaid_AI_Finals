using UnityEngine;
using UnityEngine.AI;

namespace Platformer
{
    public class EnemyDeathState : EnemyBaseState
    {
        public EnemyDeathState(Enemy me, PlayerController player, NavMeshAgent agent) : base(me, player, agent) { }

        public override void OnEnter()
        {
            Debug.Log($"{me.name} died!");

            me.Die();
        }
    }
}
