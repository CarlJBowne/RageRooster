using System;
using System.Collections;
using Assets.Scripts.Actors.Pickups;
using DG.Tweening;
using RageRooster.Core;
using RageRooster.Core.Save;
using UnityEngine;

[RequireComponent(typeof(Collider), typeof(RotatingPickup))]
public class HintPickup : MonoBehaviour
{
    [TextArea]
    public string hintString;

    private void OnTriggerEnter(Collider other)
    {
        if (!Gameplay.Active || other != RageRooster.Services.Player.Collider) return;
        HUD.ShowHint(hintString);
    }
}