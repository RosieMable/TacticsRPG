using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    public Tile tile { get; protected set; }
    public Directions dir;
    public Allegiance allegiance = Allegiance.Hero;
    public Job job;

    public bool IsKO => GetComponent<KOStatusEffect>() != null;

    public List<Ability> Abilities => job != null ? job.abilities : new List<Ability>();

    // HP reached 0: mark KO, free the tile, lie the model down.
    public void KnockOut()
    {
        if (IsKO)
            return;
        gameObject.AddComponent<KOStatusEffect>();
        if (tile != null && tile.content == gameObject)
            tile.content = null;
        transform.localEulerAngles = dir.ToEuler() + new Vector3(90f, 0f, 0f);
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
