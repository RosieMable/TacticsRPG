using System.Collections;
using UnityEngine;

public class InitBattleState : BattleState
{
    public override void Enter()
    {
        base.Enter();
        StartCoroutine(Init());
    }

    IEnumerator Init()
    {
        board.Load(levelData);
        Point p = new Point((int)levelData.tiles[0].x, (int)levelData.tiles[0].z);
        SelectTile(p);
        SpawnTestUnits();
        AssignProtectedUnit();
        yield return null;
        owner.ChangeState<CutSceneState>();
    }

    void SpawnTestUnits()
    {
        UnitFactory factory = owner.unitFactory;
        // Spawn hero units
        System.Type[] movementTypes = new System.Type[] { typeof(WalkMovement), typeof(FlyMovement), typeof(TeleportMovement) };
        string[] heroNames = { "Hero1", "Hero2", "Hero3" };
        
        for (int i = 0; i < 3; ++i)
        {
            Unit heroUnit = factory.CreateUnit(heroNames[i], factory.GetRandomJob(), Allegiance.Hero, movementTypes[i]);
            
            Point p = new Point((int)levelData.tiles[i].x, (int)levelData.tiles[i].z);
            heroUnit.Place(board.GetTile(p));
            heroUnit.Match();
            
            owner.AddUnit(heroUnit);
        }

        // Spawn some enemy units
        SpawnEnemyUnits();
    }

    void AssignProtectedUnit()
    {
        VictoryConditions vc = owner.victoryConditions;
        if (vc.protectedUnit != null)
            return;
        for (int i = 0; i < units.Count; ++i)
        {
            if (units[i] != null && units[i].allegiance == Allegiance.Hero)
            {
                vc.protectedUnit = units[i];
                return;
            }
        }
    }

    void SpawnEnemyUnits()
    {
        UnitFactory factory = owner.unitFactory;
        if (levelData.tiles.Count < 6) return;

        string[] enemyNames = { "Enemy1", "Enemy2" };
        
        for (int i = 0; i < 2; ++i)
        {
            Unit enemyUnit = factory.CreateUnit(enemyNames[i], factory.GetRandomJob(), Allegiance.Enemy);
            
            // Place enemies on opposite side of the board
            int tileIndex = levelData.tiles.Count - 1 - i;
            Point p = new Point((int)levelData.tiles[tileIndex].x, (int)levelData.tiles[tileIndex].z);
            enemyUnit.Place(board.GetTile(p));
            enemyUnit.Match();
            
            owner.AddUnit(enemyUnit);
        }
    }
}
