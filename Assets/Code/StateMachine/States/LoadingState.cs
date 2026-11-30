using StateMachine.Core;
using MazeGame.Core;
using MazeGame.Components.Controllers;
using UnityEngine;
using UnityEngine.SceneManagement;
using MazeGame.Components;
using MazeGame.Maze;

namespace StateMachine.States
{
    public class LoadingState : BaseState
    {
        public LoadingState(StateMachine.Core.StateMachine fsm) : base(fsm)
        {
        }

        public override void StartState()
        {
            base.StartState();
            Game.m_dialogueDatabase = new DialogueDatabase();
            SceneManager.LoadSceneAsync("Level", LoadSceneMode.Additive);
            SceneManager.LoadSceneAsync("Intro", LoadSceneMode.Additive);
        }

        public override void UpdateState()
        {
            Scene s1 = SceneManager.GetSceneByName("Level");
            Scene s2 = SceneManager.GetSceneByName("Intro");

            if (s1.isLoaded && s2.isLoaded)
            {
                Game.m_levelController = (LevelController)Game.GetController(s1);
                Game.m_introController = (IntroController)Game.GetController(s2);
                if (Game.m_levelController != null)
                {
                    PlayerComponent pc = GameObject.FindAnyObjectByType<PlayerComponent>(FindObjectsInactive.Include);
                    Game.m_player = new Player(pc);
                    EnemyComponent ec = GameObject.FindAnyObjectByType<EnemyComponent>(FindObjectsInactive.Include);
                    Game.m_enemy = new MazeGame.Core.Enemy(ec);
                    Game.m_levelController.Deactive();
                    Game.m_introController.Deactive();

                    SceneManager.SetActiveScene(s1);
                    Maze m = Game.m_levelController.m_visualRoot.GetComponentInChildren<Maze>();

                    
                    if (m != null)
                    {
                        Game.m_maze = m;
                        CellComponent[] comps = Game.m_levelController.m_visualRoot.GetComponentsInChildren<CellComponent>(true);

                        if (comps.Length > 0)
                        {
                            Cell[] cells = new Cell[comps.Length];
                            for (int i = 0; i < comps.Length; i++)
                            {
                                if (comps[i].m_floor)
                                {
                                    cells[i] = new RoomCell();
                                }
                                else
                                {
                                    cells[i] = new WallCell();
                                    MeshRenderer mr = comps[i].gameObject.GetComponentInChildren<MeshRenderer>();
                                    if (mr != null && mr.sharedMaterial != null)
                                    {
                                        mr.sharedMaterial.SetColor("_Color", Settings.CreateInstance().m_color);
                                    }
                                }
                                cells[i].m_instacedGo = comps[i].gameObject;
                            }
                            Game.m_maze.m_maze = cells;
                            Game.m_maze.m_indiciesCount = cells.Length;
                        }
                        else
                        {
                            // Sahnedeki objelerde CellComponent yoksa, Maze altındaki tüm çocuk objelerden zeminleri topla
                            System.Collections.Generic.List<Cell> fallbackCells = new System.Collections.Generic.List<Cell>();
                            foreach (Transform child in m.transform)
                            {
                                // Adında "Wall" geçmeyen veya yüksekliği duvar olmayan objeleri oda (RoomCell) say
                                if (!child.name.ToLower().Contains("wall"))
                                {
                                    RoomCell rc = new RoomCell();
                                    rc.m_instacedGo = child.gameObject;
                                    fallbackCells.Add(rc);
                                }
                            }
                            Game.m_maze.m_maze = fallbackCells.ToArray();
                            Game.m_maze.m_indiciesCount = fallbackCells.Count;
                            Debug.Log("Fallback ile yüklenen oda sayısı: " + fallbackCells.Count);
                        }
                    }

                    m_stateMachine.AddParameter("Intro", true);
                }
            }
        }
    }
}
