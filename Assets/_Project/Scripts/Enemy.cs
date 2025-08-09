using KBCore.Refs;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.AI;
using Utilities;

namespace Platformer {
    public class Enemy : ValidatedMonoBehaviour
    {
        [Header("References")]
        [SerializeField, Self] NavMeshAgent _agent;
        [SerializeField, Self] Health _health;
        [SerializeField, Self] Animator _animator;
        [SerializeField, Anywhere] PlayerController _player;

        [Header("Settings")]
        [SerializeField] float _attackRange;

        StateMachine _sm;
        bool _isInAttackRange;

        CountdownTimer _attackCooldownTimer;

        private void Awake()
        {
            _attackCooldownTimer = new CountdownTimer(2);

            SetupStateMachine();
        }

        void SetupStateMachine()
        {
            _sm = new StateMachine();

            var chase = new EnemyChaseState(this, _player, _agent);
            var attack = new EnemyAttackState(this, _player, _agent, _attackCooldownTimer);
            var death = new EnemyDeathState(this, _player, _agent);

            At(chase, attack, new FuncPredicate(() => _isInAttackRange));
            At(attack, chase, new FuncPredicate(() => !_isInAttackRange && _attackCooldownTimer.IsFinished));
            Any(death, new FuncPredicate(() => _health.IsDead));

            _sm.SetState(chase);
        }


        void At(IState from, IState to, IPredicate condition) => _sm.AddTransition(from, to, condition);
        void Any(IState to, IPredicate condition) => _sm.AddAnyTransition(to, condition);

        private void FixedUpdate()
        {
            _sm.FixedUpdate();
            _isInAttackRange = Vector3.Distance(transform.position, _player.transform.position) <= _attackRange;
        }

        private void Update()
        {
            _attackCooldownTimer.Tick(Time.deltaTime);
            _sm.Update();
            _animator.SetFloat("Speed", _agent.velocity.magnitude);
        }

        public void Die()
        {
            Destroy(gameObject);
        }
    }
}
