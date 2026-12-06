using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    public Tile tile { get; protected set; }
    public Directions dir;
    public Allegiance allegiance = Allegiance.Hero;
    public Job job;

    static readonly List<Ability> noAbilities = new List<Ability>();

    Stats _stats;
    // Lazy: UnitFactory may add Stats after Unit.Awake.
    public Stats stats => _stats != null ? _stats : (_stats = GetComponent<Stats>());

    Rank _rank;
    public Rank rank => _rank != null ? _rank : (_rank = GetComponent<Rank>());

    Movement _movement;
    // Lazy: movement component can be swapped after Awake.
    public Movement movement => _movement != null ? _movement : (_movement = GetComponent<Movement>());

    public bool IsKO { get; private set; }

    public event Action<Unit> KnockedOut;

    public List<Ability> Abilities => job != null ? job.abilities : noAbilities;

    void Awake()
    {
        Stats s = stats;
        if (s != null)
            s.Changed += OnStatChanged;
    }

    void OnDestroy()
    {
        if (_stats != null)
            _stats.Changed -= OnStatChanged;
    }

    void OnStatChanged(Stats sender, StatType type, int oldValue, int newValue)
    {
        if (type == StatType.HP && newValue <= 0 && oldValue > 0)
            KnockOut();
    }

    // HP reached 0: mark KO, free the tile, lie the model down. Idempotent.
    void KnockOut()
    {
        if (IsKO)
            return;
        IsKO = true;
        gameObject.AddComponent<KOStatusEffect>();
        if (tile != null && tile.content == gameObject)
            tile.content = null;
        transform.localEulerAngles = dir.ToEuler() + new Vector3(90f, 0f, 0f);
        if (KnockedOut != null)
            KnockedOut(this);
    }

    public void Place(Tile target)
    {
        //Make sure old tile location is not still pointing to this unity
        if (tile != null && tile.content == gameObject)
            tile.content = null;

        //Link unit and tile references;
        tile = target;

        if (target != null)
            target.content = gameObject;
    }

    public void Match()
    {
        transform.localPosition = tile.center;
        transform.localEulerAngles = dir.ToEuler();
    }
}
