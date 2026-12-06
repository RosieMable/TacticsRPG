using System.Collections;
using System.Collections.Generic;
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
        // Create unit factory if it doesn't exist
        UnitFactory factory = UnitFactory.Instance;
        if (factory == null)
        {
            GameObject factoryGO = new GameObject("UnitFactory");
            factory = factoryGO.AddComponent<UnitFactory>();
            factory.unitPrefab = owner.heroPrefab;
            
            // Load materials from Resources folder
            factory.allyMaterial = Resources.Load<Material>("Materials/HeroMaterial");
            factory.enemyMaterial = Resources.Load<Material>("Materials/EnemyMaterial");
            
            // If materials not found in Resources, try to find default materials
            if (factory.allyMaterial == null)
            {
                Debug.LogWarning("Hero material not found in Resources/Materials/. Using default material.");
                // Create a simple colored material as fallback
                factory.allyMaterial = new Material(Shader.Find("Standard"));
                factory.allyMaterial.color = Color.blue;
            }
            
            if (factory.enemyMaterial == null)
            {
                Debug.LogWarning("Enemy material not found in Resources/Materials/. Using default material.");
                // Create a simple colored material as fallback
                factory.enemyMaterial = new Material(Shader.Find("Standard"));
                factory.enemyMaterial.color = Color.red;
            }
        }

        // Spawn hero units
        System.Type[] movementTypes = new System.Type[] { typeof(WalkMovement), typeof(FlyMovement), typeof(TeleportMovement) };
        string[] heroNames = { "Hero1", "Hero2", "Hero3" };
        
        for (int i = 0; i < 3; ++i)
        {
            // Use UnitFactory to create units with proper stats
            Unit heroUnit = factory.CreateUnit(heroNames[i], factory.GetRandomJob(), Allegiance.Hero);
            
            // Place on board
            Point p = new Point((int)levelData.tiles[i].x, (int)levelData.tiles[i].z);
            heroUnit.Place(board.GetTile(p));
            heroUnit.Match();
            
            // Override movement component for variety
            Movement currentMovement = heroUnit.GetComponent<Movement>();
            if (currentMovement != null)
                DestroyImmediate(currentMovement);
                
            Movement newMovement = heroUnit.gameObject.AddComponent(movementTypes[i]) as Movement;
            // Range and jumpHeight are automatically calculated from stats
            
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
        UnitFactory factory = UnitFactory.Instance;
        if (factory == null || levelData.tiles.Count < 6) return;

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
