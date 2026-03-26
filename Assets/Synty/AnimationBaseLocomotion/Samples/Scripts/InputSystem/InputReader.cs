// Copyright (c) 2024 Synty Studios Limited. All rights reserved.
//
// Use of this software is subject to the terms and conditions of the Synty Studios End User Licence Agreement (EULA)
// available at: https://syntystore.com/pages/end-user-licence-agreement
//
// Modified: Replaced Unity Input System with legacy UnityEngine.Input.

using System;
using UnityEngine;

namespace Synty.AnimationBaseLocomotion.Samples.InputSystem
{
    public class InputReader : MonoBehaviour
    {
        public Vector2 _mouseDelta;
        public Vector2 _moveComposite;

        public float _movementInputDuration;
        public bool _movementInputDetected;

        public Action onAimActivated;
        public Action onAimDeactivated;

        public Action onCrouchActivated;
        public Action onCrouchDeactivated;

        public Action onJumpPerformed;

        public Action onLockOnToggled;

        public Action onSprintActivated;
        public Action onSprintDeactivated;

        public Action onWalkToggled;

        private bool _sprintHeld;
        private bool _crouchHeld;
        private bool _aimHeld;

        private void Update()
        {
            // Look - mouse delta
            _mouseDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

            // Move - WASD / arrow keys
            _moveComposite = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            _movementInputDetected = _moveComposite.magnitude > 0;

            // Jump - Space (single press)
            if (Input.GetKeyDown(KeyCode.Space))
            {
                onJumpPerformed?.Invoke();
            }

            // ToggleWalk - CapsLock (single press)
            if (Input.GetKeyDown(KeyCode.CapsLock))
            {
                onWalkToggled?.Invoke();
            }

            // Sprint - Shift (hold)
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                _sprintHeld = true;
                onSprintActivated?.Invoke();
            }
            if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                _sprintHeld = false;
                onSprintDeactivated?.Invoke();
            }

            // Crouch - Ctrl (hold)
            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                _crouchHeld = true;
                onCrouchActivated?.Invoke();
            }
            if (Input.GetKeyUp(KeyCode.LeftControl))
            {
                _crouchHeld = false;
                onCrouchDeactivated?.Invoke();
            }

            // Aim - Right mouse button (hold)
            if (Input.GetMouseButtonDown(1))
            {
                _aimHeld = true;
                onAimActivated?.Invoke();
            }
            if (Input.GetMouseButtonUp(1))
            {
                _aimHeld = false;
                onAimDeactivated?.Invoke();
            }

            // LockOn - Middle mouse button (single press)
            if (Input.GetMouseButtonDown(2))
            {
                onLockOnToggled?.Invoke();
                onSprintDeactivated?.Invoke();
            }
        }
    }
}
