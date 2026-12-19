using System.Collections;
using System.Collections.Generic;
using EditorAttributes;
using JetBrains.Annotations;
using RageRooster.Core;
using RageRooster.Core.Save;
using RageRooster.Core.World;
using UnityEngine;
using Utilities.Xtensions;
using static RageRooster.Services;

/// <summary>
/// A set point in the world where the player can spawn. <br/>
/// When activated it moves the player to the exact transform position.
/// </summary>
public class SpawnPoint : RoomActor
{

    /// <summary>
    /// The ID of this SpawnPoint within the Room it belongs to.
    /// </summary>
    public int ID => Root.Spawns.IndexOf(this);
    /// <summary>
    /// Whether the player should rotate to the forward direction of the <see cref="SpawnPoint"/>.
    /// </summary>
    public bool rotate = true;
    /// <summary>
    /// Whether the player should snap downwards to the nearest floor when spawned.
    /// </summary>
    public bool snapToFloor = true;

    public string DesiredName(int wouldBeIndex)
    {
        if (!badNames.Contains(gameObject.name)) return gameObject.name;
        if (!badNames.Contains(transform.parent.gameObject.name)) return transform.parent.gameObject.name + "_Spawn";
        return $"{wouldBeIndex}_Spawn";
    }
    private static List<string> badNames = new()
    {
        "SpawnPoint", "Spawn Point", "Spawn", "spawn", "spawnpoint", "spawn point", "spawnPoint",
        "SavePoint", "Save Point", "Save", "save", "savepoint", "save point", "savePoint"
    };


    /// <summary>
    /// Places the player at this <see cref="SpawnPoint"/>'s position.
    /// </summary>
    public void SpawnPlayerAt()
    {
        //Cast downwards and get point.
        Vector3 target = transform.position;
        if (snapToFloor && Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit)) target = hit.point;

        Player.InstantMove(target, rotate ? transform.eulerAngles.y : null);
        //Player.MovementBody.InstantSnapToFloor(); 
    }

    public void SetAsReturnLocation() => RoomManager.ReturnDestination = GetDestination();

    /// <returns>The <see cref="Destination"/> this <see cref="SpawnPoint"/> goes to.</returns>
    public Destination GetDestination() => new(Root.asset, ID);

#if UNITY_EDITOR
    public override void OnRegister()
    {
        Root.Spawns.Add(this, true);
        Root.asset.spawnPointNames.Add(DesiredName(Root.asset.spawnPointNames.Count));
    }
    public override void OnDeregister()
    {
        Root.asset.spawnPointNames.RemoveAt(Root.Spawns.IndexOf(this));
        Root.Spawns.Remove(this);
    }
    public override void OnSave()
    {
        if (!Root.Spawns.Contains(this)) return;
        while (Root.asset.spawnPointNames.Count < Root.Spawns.IndexOf(this)) Root.asset.spawnPointNames.Add("");
        Root.asset.spawnPointNames[Root.Spawns.IndexOf(this)] = DesiredName(Root.Spawns.IndexOf(this));
    }
#endif

#if UNITY_EDITOR
    [Button("Play from here.")]
    private void BeginFromHere()
    {
        UnityEditor.EditorApplication.isPlaying = true;
        Gameplay.BeginEditor(new(Root.asset, ID));
    }

    [UnityEditor.MenuItem("GameObject/Create Spawn Point", false, 0)]
    public static void CreateSpawnPoint()
    {
        GameObject newObject = new("SpawnPoint");
        UnityEditor.Undo.RegisterCreatedObjectUndo(newObject, "Create Spawn Point");
        SpawnPoint spawnPoint = newObject.AddComponent<SpawnPoint>();
        if (UnityEditor.Selection.activeTransform != null)
            newObject.transform.SetParent(UnityEditor.Selection.activeTransform);
    }


#endif
}