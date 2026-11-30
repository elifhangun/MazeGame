using UnityEngine;
using UnityEngine.AI;
using StateMachine.Core;
using MazeGame.Core;

namespace StateMachine.States.Enemy
{
    public class RoamingState : BaseState
    {
        private bool m_isMoving = false;

        public RoamingState(StateMachine.Core.StateMachine fsm) : base(fsm)
        {
            m_stateMachine = fsm;
        }

        public override void UpdateState()
        {
            NavMeshAgent agent = Game.m_enemy?.m_comp?.m_agent;

            // Agent aktif değilse veya henüz bir NavMesh üzerine yerleşmediyse hata vermesini önle
            if (agent == null || !agent.enabled || !agent.isOnNavMesh)
            {
                return;
            }

            if (!m_isMoving)
            {
                Vector3 rpos = Game.m_maze.GetRandomCell(Time.renderedFrameCount);
                agent.SetDestination(rpos);
                m_isMoving = true;
            }

            // Yol henüz hesaplanıyorsa (pathPending) remainingDistance 0 dönebilir, bekle
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                m_isMoving = false;
            }


            if (agent == null || !agent.enabled || !agent.isOnNavMesh)
            {
                Debug.LogWarning("Enemy NavMesh üzerinde DEĞİL! Level sahnesinden Bake al.");
                return;
            }

            if (!m_isMoving)
            {
                Vector3 rpos = Game.m_maze.GetRandomCell(Time.renderedFrameCount);
                Debug.Log("Enemy Yeni Hedef: " + rpos);
                agent.SetDestination(rpos);
                m_isMoving = true;
            }

            Game.m_gameData.m_enemyPosition = agent.transform.position;
            Game.m_gameData.m_enemyDestination = agent.destination;
        }
    }
}