using System;
using System.Collections.Generic;
using System.Text;
using SLS.Singletons;
using UnityEngine;

namespace Assets.Scripts.Actors.Pickups
{
    public class RotatingPickup : MonoBehaviour
    {
        private Vector3 initPosition;

        private void OnEnable()
        {
            RotatingPickupManager.Add(this);
            initPosition = transform.position;
        }
        private void OnDisable() => RotatingPickupManager.Remove(this);

        public void Rotate(float height, float rotation)
        {
            transform.position = new(initPosition.x, initPosition.y + height, initPosition.z);
            transform.eulerAngles = new(transform.eulerAngles.x, rotation, transform.eulerAngles.z);
        }
    }
    public class RotatingPickupManager : MonoBehaviour
    {
        private static Singleton<RotatingPickupManager> S = new(() => StaticComponents.Add<RotatingPickupManager>());
        public static RotatingPickupManager Get => S.Get;
        public static bool Active => S.Active;
        private static List<RotatingPickup> pickups = new();

        public float rotateRate = 120;
        public float bobMult = 0.2f;

        private void FixedUpdate()
        {
            float height = Mathf.Sin(Time.time * bobMult) * .5f;
            float rotation = Time.time * rotateRate;
            for (int i = 0; i < pickups.Count; i++) pickups[i].Rotate(height, rotation);
        }

        public static void Add(RotatingPickup item)
        {
            if (!Active) { var g = Get; }
            pickups.Add(item);
        }
        public static void Remove(RotatingPickup item) => pickups.Remove(item);
    }

}
