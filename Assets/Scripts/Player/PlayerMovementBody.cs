using System;
using System.Collections;
using System.Collections.Generic;
using EditorAttributes;
using RageRooster.Core.Save;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;
using SLS.Singletons;
using Utilities.Xtensions;
using Cinemachine.Utility;
using RageRooster.Core.World;
using SLS.Physics3D;
using SLS.StateMachineUltimate;
using SLS.StateMachineUltimate.Signals;

using RageRooster.Player;
using SLS.ListUtilities;




#if UNITY_EDITOR
using UnityEditor.UIElements;
using UnityEditor;
using System.Reflection;
#endif


namespace RageRooster.Player
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider), typeof(NavMeshAgent))]
    public sealed class PlayerMovementBody : MovementBody
    {
        #region Config
        /// <summary>
        /// Angle threshold for Bonking.
        /// </summary>
        [SerializeField] float bonkThreshold = 15;
        [SerializeField] float moveUpdateThresholdSqr = 4;
        //[SerializeField] float platformDetectionFactor = 3;
        //[SerializeField] float platformLockRadius = .25f;

        internal bool canDoDoubleJump = true;

        #endregion

        #region LifeCycle

        protected override void Awake()
        {
            base.Awake();
            Singleton.Register(this);
        }
        private void Start()
        {
            ////Do this again because no matter what I tell this system to do nothing ever works correctly.
            //if (Resolvers.groundedResolver != null && Ground.InstantSnapToFloor(out RaycastHit hit))
            //{
            //    Ground.Land(hit);
            //    Resolvers.Update(Resolvers.groundedResolver);
            //}
            //else if (Resolvers.airborneResolver != null)
            //{
            //    Resolvers.Update(Resolvers.airborneResolver);
            //}
            //else enabled = false; //WTF.

        }

        void OnDestroy() => Singleton.Deregister(this);

        static readonly Singleton<PlayerMovementBody> Singleton = new();
        public static PlayerMovementBody Get => Singleton.Get;
        public static bool TryGet(out PlayerMovementBody result) => Singleton.TryGet(out result);
        public static bool Loaded => Singleton.Active;

        #endregion LifeCycle
        private static readonly int CurrentSpeedHash = "CurrentSpeed".Hash();

        public void ReturnToNeutral(bool doCrossFade = true)
        {
            if (Anchor.SweepStandable(out _))
            {
                Player.StateMachine.IdleWalk.State.Enter();
                if (doCrossFade) Player.Animator.CrossFade("GroundBasic", .1f);
            }
            else Player.StateMachine.Airborne.Enter();
        }

        protected override void FixedUpdate()
        {
            if (DISABLE_PHYSICS_BODIES) return;
            if (Resolver == null) return;

            if (Velocity != null && Player.Active && Player.Animator != null)
                Player.Animator.SetFloat(CurrentSpeedHash, Velocity.magnitudeH);
            if (PlayerStats.Active != null && PlayerStats.Active.d_moonJump && Input.Jump.IsPressed()) Velocity.u = 10f;

            if (Anchor.Airborne && Player.StateMachine.Grounded) Player.StateMachine.Falling.Enter();

            Vector3 prePos = Position;

            base.FixedUpdate();


#if UNITY_EDITOR
            if (Debug.DisplayDebugString)
                DebugRR.DebugTextOverlay.SetText(Debug.StringBuilder.ToString());
#endif

            movementTimer += (Position - prePos).sqrMagnitude;
            if (movementTimer >= moveUpdateThresholdSqr)
            {
                movementTimer %= movementTimer;
                MovingUpdateAction?.Invoke();
            }
        }
        private float movementTimer = 0;


        public override void OnAnchor(bool wasntGrounded, bool objectChange)
        {
            SelectGroundResolver();
            Player.StateMachine.Signal(new("Land", ignoreLock: true));
            canDoDoubleJump = true; //I still don't like this being part of this script of all things.
            if (Player.Controller.CheckJumpBuffer()) Player.StateMachine.Signal("Jump");
        }
        public override void OnDeanchor()
        {

        }

        public override void WalkOff()
        {
            Anchor.DeAnchor();
            Player.StateMachine.Signal(new("WalkOff", ignoreLock: true));
        }

        public bool LastChanceStopper(Vector3 velocity, Vector3 normal)
        {
            if (Vector3.Angle(velocity, -normal) < bonkThreshold && Player.StateMachine.Signal(new("Bonk", 0, true)))
            {
                this.Velocity.ZeroOut();
                return true;
            }
            return false;
        }

        #region Other

        internal static System.Action MovingUpdateAction;

        public VolcanicVent CurrentVent
        {
            get => currentVent;
            set
            {
                currentVent = value;
                Player.StateMachine.Signal(new(value != null ? "EnterVent" : "ExitVent", 0, true));
            }
        }
        VolcanicVent currentVent;
        public bool isOverVent => currentVent != null;

        #endregion Other
        /*
    #if UNITY_EDITOR

        [CustomEditor(typeof(PlayerMovementBody))]
        new public class Editor : MovingBody.Editor
        {
            PropertyField BonkField;

            public override void MakeConfigTab()
            {
                base.MakeConfigTab();
                BonkField = new PropertyField(serializedObject.FindProperty(nameof(PlayerMovementBody.bonkThreshold)));
                ConfigTab.Add(BonkField);
            }
        }
    #endif
        */
    }
}