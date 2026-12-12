using System;
using System.Collections.Generic;
using System.Text;
using Assets.Scripts.Actors.Pickups;
using RageRooster.Core;
using RageRooster.Core.Save;
using SLS.Singletons;
using UnityEngine;

namespace Assets.Scripts.Actors
{
    [RequireComponent(typeof(Collider), typeof(RotatingPickup))]

    public class CurrencyPickup : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (!Gameplay.Active || other != RageRooster.Services.Player.Collider) return;
            SaveData.Active.progress.Currency.Value++;
            gameObject.SetActive(false);
        }
    }

}
