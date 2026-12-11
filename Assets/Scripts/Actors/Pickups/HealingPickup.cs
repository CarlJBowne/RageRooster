using System;
using System.Collections.Generic;
using System.Text;
using Assets.Scripts.Actors.Pickups;
using UnityEngine;

namespace Assets.Scripts.Actors
{
    [RequireComponent(typeof(Collider), typeof(RotatingPickup))]
    public class HealingPickup : MonoBehaviour
    {
        public int HealAmount = 1;


        private void OnTriggerEnter(Collider other)
        {
            if (other != RageRooster.Services.Player.Collider) return;
            gameObject.SetActive(false);
        }
    }
}
