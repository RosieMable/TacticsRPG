using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleController : StateMachine
{
    [Header("Core Components")]
    public CameraRig cameraRig;
    public Board board;
    public LevelData levelData;
    public Transform tileSelectionIndicator;
    public Point pos;

    [Header("Prefabs")]
    public GameObject heroPrefab;
    public GameObject enemyPrefab;

    [Header("Battle Management")]
    public Tile currentTile { get { return board.GetTile(pos); } }
    public TurnOrderController turnOrderController;
    public VictoryConditions victoryConditions;
    public BattleHUD hud;

    private void Awake()
    {
        // Initialize turn order controller
        if (turnOrderController == null)
            turnOrderController = gameObject.AddComponent<TurnOrderController>();
            
        // Initialize victory conditions
        if (victoryConditions == null)
            victoryConditions = gameObject.AddComponent<VictoryConditions>();
        if (hud == null)
            hud = gameObject.AddComponent<BattleHUD>();
            
        // Ensure conversation controller exists as child for cut scenes
        ConversationController conversationController = GetComponentInChildren<ConversationController>();
        if (conversationController == null)
        {
            GameObject conversationGO = new GameObject("ConversationController");
            conversationGO.transform.SetParent(transform);
            conversationController = conversationGO.AddComponent<ConversationController>();
        }
    }

    private void Start()
    {
        ChangeState<InitBattleState>();
    }

    #region Turn Management
    //Instance of Turn, list of all Unity in battle and AbilityMenuPanelController
    public AbilityMenuPanelController abilityMenuPanelController;
    public StatPanelController statPanelController;
    public Turn turn = new Turn();
    public List<Unit> units = new List<Unit>();

    // Single registration point: list, turn order, KO removal.
    public void AddUnit(Unit unit)
    {
        units.Add(unit);
        turnOrderController.AddUnit(unit);
        unit.KnockedOut += RemoveUnit;
    }

    // Dead units leave the battle entirely (list, turn order, board, scene)
    public void RemoveUnit(Unit unit)
    {
        unit.KnockedOut -= RemoveUnit;
        units.Remove(unit);
        turnOrderController.RemoveUnit(unit);
        if (unit.tile != null && unit.tile.content == unit.gameObject)
            unit.tile.content = null;
        Destroy(unit.gameObject);
    }

    #endregion
}
