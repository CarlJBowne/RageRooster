using System;
using System.Collections.Generic;
using System.Text;
using RageRooster.Player;
using UnityEngine;

namespace Assets.Scripts.Actors
{
    public class UpgradeUtility : MonoBehaviour
    {
        public PlayerStats.Upgrade targetUpgrade;
        public bool value = true;

        public void Activate() => PlayerStats.Active.SetUpgrade(targetUpgrade, value);
    }
}
