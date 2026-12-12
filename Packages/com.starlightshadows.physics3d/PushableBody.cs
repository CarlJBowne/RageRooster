using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using SLS.Physics3D;
using UnityEngine;

namespace SLS.Physics
{
    [RequireComponent(typeof(MovementBody))]
    public class PushableBody : MonoBehaviour, IPushable
    {
        [field: SerializeField] public MovementBody Body { get; private set; }
        [field: SerializeField] public int PushPriority { get; set; } = 0;

        public IPushable active { get; private set; }
        private bool blockedThisFrame = false;

        private void Reset() => Body = GetComponent<MovementBody>();
        private void Awake()
        {
            Body.collisionOverrides.Add(this);
            active = this;
        }
        public bool RecievePush(IPushable source, Vector3 direction, float distance, out float acceptedDistance)
        {
            if (blockedThisFrame || !Body)
            {
                acceptedDistance = 0f;
                return false;
            }

            float targetShare = 0.5f;

            if (source.PushPriority > PushPriority || PushPriority == 0f) targetShare = 1f;
            else if (source.PushPriority < PushPriority || source.PushPriority == 0f) targetShare = 0f;
            else
            {
                float sourceMass = source.Body.RB.mass;
                float targetMass = Body.RB.mass;
                targetShare = sourceMass / (sourceMass + targetMass);
            }

            acceptedDistance = Mathf.Max(0f, distance * Mathf.Clamp01(targetShare));

            if (acceptedDistance < 0.001f) return false;

            Vector3 push = direction.normalized * acceptedDistance;

            // Do not push the target through an ordinary collider.
            if (Body.Sweep(push, out PhysicsSweep chainHit) && chainHit.distance >= 0f)
            {
                acceptedDistance = Mathf.Min(acceptedDistance, chainHit.distance);
                push = direction.normalized * acceptedDistance;
            }

            if (acceptedDistance < 0.001f) return false;

            blockedThisFrame = true;
            Body.Position += push;
            StartCoroutine(ResetPushBlock());
            IEnumerator ResetPushBlock()
            {
                yield return new WaitForFixedUpdate();
                blockedThisFrame = false;
            }

            return true;
        }

        public void CollisionOverride(ref PhysicsSweep collision)
        {
            if (!Body || blockedThisFrame || !collision.anchorPoint.collider) return;

            Vector3 direction = collision.input.sqrMagnitude > 0.001f
                    ? collision.input.normalized
                    : -collision.normal.normalized;

            float distance = Mathf.Max(collision.distance, collision.input.magnitude);

            if (collision.anchorPoint.collider.TryGetComponent(out IPushable target))
            {
                target = target.active;

                if (target.RecievePush(this, direction, distance, out float acceptedDistance))
                {
                    collision.hit = false;
                    collision.distance = acceptedDistance;
                }

                return;
            }
            else if (collision.anchorPoint.collider.TryGetComponent(out Rigidbody rb))
            {
                Vector3 relativeVelocity = Body.Velocity.Global - rb.linearVelocity;

                float impact = Mathf.Max(0f, Vector3.Dot(relativeVelocity, direction));

                if (rb.isKinematic)
                {
                    rb.MovePosition(rb.position + direction * distance);
                    collision.hit = false;
                }
                else
                {
                    float sourceMass = Body.RB.mass;
                    float reducedMass = sourceMass * rb.mass / (sourceMass + rb.mass);
                    rb.AddForceAtPosition(direction * impact * reducedMass, collision.anchorPoint.point, ForceMode.Impulse);
                }
            }
        }
        public void Override(IPushable Override, bool remove = false)
        {
            IPushable oldTarget = remove ? Override : this;
            IPushable newTarget = remove ? this : Override;
            active = newTarget;

            int id = Body.collisionOverrides.IndexOf(oldTarget);
            Body.collisionOverrides[id] = newTarget;
        }
    }
}
