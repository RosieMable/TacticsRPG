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

    [SerializeField] UnitFactory _unitFactory;
    public UnitFactory unitFactory => _unitFactory;

    [Header("Battle Management")]
    public Tile currentTile { get { return board.GetTile(pos); } }
    public TurnOrderController turnOrderController;
    public VictoryConditions victoryConditions;
    public BattleHUD hud;

    private void Awake()
    {
        if (_unitFactory == null)
            _unitFactory = GetComponent<UnitFactory>();
        if (_unitFactory == null)
            _unitFactory = FindAnyObjectByType<UnitFactory>();
        if (_unitFactory == null)
        {
            _unitFactory = gameObject.AddComponent<UnitFactory>();
            _unitFactory.unitPrefab = heroPrefab;
            _unitFactory.allyMaterial = Resources.Load<Material>("Materials/HeroMaterial");
            _unitFactory.enemyMaterial = Resources.Load<Material>("Materials/EnemyMaterial");
            Debug.Assert(_unitFactory.allyMaterial != null && _unitFactory.enemyMaterial != null, "Resources/Materials/HeroMaterial and EnemyMaterial required", this);
        }

        if (turnOrderController == null)
            turnOrderController = gameObject.AddComponent<TurnOrderController>();
            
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
    public IReadOnlyList<Unit> units => turnOrderController.Units;

    // Single registration point: turn order registry + KO removal.
    public event System.Action<Unit> UnitAdded;

    public void AddUnit(Unit unit)
    {
        turnOrderController.AddUnit(unit);
        unit.KnockedOut += RemoveUnit;
        UnitAdded?.Invoke(unit);
    }

    // Dead units leave the battle entirely (list, turn order, board, scene)
    public void RemoveUnit(Unit unit)
    {
        unit.KnockedOut -= RemoveUnit;
        turnOrderController.RemoveUnit(unit);
        if (unit.tile != null && unit.tile.content == unit.gameObject)
            unit.tile.content = null;
        Destroy(unit.gameObject);
    }

    #endregion
}
