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
            if (agent == null || !agent.enabled)
            {
                return;
            }

            // 1. Düşman havada/duvarda kaldıysa en yakın mavi NavMesh yüzeyine oturt
            if (!agent.isOnNavMesh)
            {
                if (NavMesh.SamplePosition(agent.transform.position, out NavMeshHit hit, 100f, NavMesh.AllAreas))
                {
                    agent.Warp(hit.position);
                }
                else
                {
                    Debug.LogError("Enemy etrafında mavi NavMesh yüzeyi bulamadı!");
                    return;
                }
            }

            // 2. Yeni hedef seç ve Console'a yazdır
            if (!m_isMoving)
            {
                Vector3 rpos = Game.m_maze.GetRandomCell(Time.renderedFrameCount);
                Debug.Log("Enemy hedefi: " + rpos);
                agent.SetDestination(rpos);
                m_isMoving = true;
            }

            // 3. Hedefe ulaştıysa yeni hedef seçmeye hazırlan
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                m_isMoving = false;
            }

            Game.m_gameData.m_enemyPosition = agent.transform.position;
            Game.m_gameData.m_enemyDestination = agent.destination;
        }
    }
}