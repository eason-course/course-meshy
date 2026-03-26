using UnityEngine;

/// <summary>
/// 簡易移動控制器，搭配 Synty AnimationBaseLocomotion 的 Animator Controller 使用。
/// 角色需要：Animator（指定 Synty 的 AC_Polygon_Masculine 或 Feminine）、CharacterController、此腳本。
/// Inspector 中指定 SimpleThirdPersonCamera。
/// </summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CharacterController))]
public class SimpleLocomotionController : MonoBehaviour
{
    [Header("外部參考")]
    [SerializeField] private SimpleThirdPersonCamera _camera;

    [Header("移動速度")]
    [SerializeField] private float _walkSpeed = 1.4f;
    [SerializeField] private float _runSpeed = 2.5f;
    [SerializeField] private float _sprintSpeed = 6f;
    [SerializeField] private float _speedDamping = 10f;
    [SerializeField] private float _rotationSmoothing = 10f;

    [Header("跳躍 / 重力")]
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private float _gravityMultiplier = 2f;

    [Header("地面偵測")]
    [SerializeField] private float _groundCheckDistance = 0.3f;
    [SerializeField] private float _groundCheckOffset = 0.1f;
    [SerializeField] private LayerMask _groundLayer = ~0;

    [Header("墜落防呆")]
    [SerializeField] private float _fallResetHeight = -10f;

    // Animator 參數 Hash — 對應 Synty Animator Controller
    private static readonly int MoveSpeed = Animator.StringToHash("MoveSpeed");
    private static readonly int CurrentGait = Animator.StringToHash("CurrentGait");
    private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int IsJumping = Animator.StringToHash("IsJumping");
    private static readonly int IsCrouching = Animator.StringToHash("IsCrouching");
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");
    private static readonly int IsStopped = Animator.StringToHash("IsStopped");
    private static readonly int IsStrafing = Animator.StringToHash("IsStrafing");
    private static readonly int IsStarting = Animator.StringToHash("IsStarting");
    private static readonly int IsTurningInPlace = Animator.StringToHash("IsTurningInPlace");
    private static readonly int StrafeDirectionX = Animator.StringToHash("StrafeDirectionX");
    private static readonly int StrafeDirectionZ = Animator.StringToHash("StrafeDirectionZ");
    private static readonly int ForwardStrafe = Animator.StringToHash("ForwardStrafe");
    private static readonly int CameraRotationOffset = Animator.StringToHash("CameraRotationOffset");
    private static readonly int FallingDuration = Animator.StringToHash("FallingDuration");
    private static readonly int MovementInputHeld = Animator.StringToHash("MovementInputHeld");
    private static readonly int MovementInputPressed = Animator.StringToHash("MovementInputPressed");
    private static readonly int MovementInputTapped = Animator.StringToHash("MovementInputTapped");
    private static readonly int ShuffleDirectionX = Animator.StringToHash("ShuffleDirectionX");
    private static readonly int ShuffleDirectionZ = Animator.StringToHash("ShuffleDirectionZ");
    private static readonly int LocomotionStartDirection = Animator.StringToHash("LocomotionStartDirection");
    private static readonly int InclineAngle = Animator.StringToHash("InclineAngle");
    private static readonly int LeanValue = Animator.StringToHash("LeanValue");
    private static readonly int HeadLookX = Animator.StringToHash("HeadLookX");
    private static readonly int HeadLookY = Animator.StringToHash("HeadLookY");
    private static readonly int BodyLookX = Animator.StringToHash("BodyLookX");
    private static readonly int BodyLookY = Animator.StringToHash("BodyLookY");

    private Animator _animator;
    private CharacterController _controller;

    public void SetCamera(SimpleThirdPersonCamera cam)
    {
        _camera = cam;
    }

    private Vector3 _velocity;
    private float _currentMaxSpeed;
    private float _speed2D;
    private float _fallingDuration;
    private bool _isSprinting;
    private bool _isCrouching;
    private bool _isWalking;
    private bool _isGrounded;
    private Vector3 _spawnPosition;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _controller = GetComponent<CharacterController>();
        _spawnPosition = transform.position;
    }

    private void Update()
    {
        if (transform.position.y < _fallResetHeight)
        {
            Respawn();
            return;
        }

        CheckGrounded();
        HandleInput();
        HandleMovement();
        UpdateAnimator();
    }

    private void Respawn()
    {
        _controller.enabled = false;
        transform.position = _spawnPosition;
        _controller.enabled = true;
        _velocity = Vector3.zero;
        _speed2D = 0f;
        _fallingDuration = 0f;
    }

    private void CheckGrounded()
    {
        Vector3 origin = transform.position + Vector3.up * _groundCheckOffset;
        _isGrounded = Physics.Raycast(origin, Vector3.down, _groundCheckOffset + _groundCheckDistance, _groundLayer);
    }

    private void HandleInput()
    {
        // 切換走路 / 跑步
        if (Input.GetKeyDown(KeyCode.CapsLock))
        {
            _isWalking = !_isWalking;
        }

        // 衝刺（按住 Shift）
        _isSprinting = Input.GetKey(KeyCode.LeftShift) && !_isCrouching;

        // 蹲下（按住 Ctrl）
        _isCrouching = Input.GetKey(KeyCode.LeftControl);
        if (_isCrouching) _isSprinting = false;

        // 跳躍
        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
        {
            _velocity.y = _jumpForce;
            _animator.SetBool(IsJumping, true);
        }
    }

    private void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        bool hasInput = h != 0f || v != 0f;

        // 以攝影機方向為基準計算移動方向
        Vector3 moveDir = Vector3.zero;
        if (_camera != null && hasInput)
        {
            moveDir = (_camera.GetForwardZeroedY() * v + _camera.GetRightZeroedY() * h).normalized;
        }

        // 目標速度
        float targetSpeed;
        if (_isCrouching || _isWalking)
            targetSpeed = _walkSpeed;
        else if (_isSprinting)
            targetSpeed = _sprintSpeed;
        else
            targetSpeed = _runSpeed;

        _currentMaxSpeed = Mathf.Lerp(_currentMaxSpeed, targetSpeed, 5f * Time.deltaTime);

        // 水平速度
        float targetX = hasInput ? moveDir.x * _currentMaxSpeed : 0f;
        float targetZ = hasInput ? moveDir.z * _currentMaxSpeed : 0f;
        _velocity.x = Mathf.Lerp(_velocity.x, targetX, _speedDamping * Time.deltaTime);
        _velocity.z = Mathf.Lerp(_velocity.z, targetZ, _speedDamping * Time.deltaTime);

        // 重力 / 落地
        if (_isGrounded && _velocity.y < 0f)
        {
            _velocity.y = -2f;
            _animator.SetBool(IsJumping, false);
            _fallingDuration = 0f;
        }
        else
        {
            _velocity.y += Physics.gravity.y * _gravityMultiplier * Time.deltaTime;
            if (!_isGrounded)
                _fallingDuration += Time.deltaTime;
        }

        _controller.Move(_velocity * Time.deltaTime);

        // 2D 速度（給 Animator 用）
        _speed2D = new Vector3(_velocity.x, 0f, _velocity.z).magnitude;
        _speed2D = Mathf.Round(_speed2D * 1000f) / 1000f;

        // 面朝移動方向
        if (hasInput && _speed2D > 0.01f)
        {
            Vector3 faceDir = new Vector3(_velocity.x, 0f, _velocity.z);
            if (faceDir != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(faceDir),
                    _rotationSmoothing * Time.deltaTime
                );
            }
        }
    }

    private void UpdateAnimator()
    {
        bool hasInput = _speed2D > 0.01f;

        // Gait: 0=Idle, 1=Walk, 2=Run, 3=Sprint
        int gait = 0;
        float runThreshold = (_walkSpeed + _runSpeed) / 2f;
        float sprintThreshold = (_runSpeed + _sprintSpeed) / 2f;
        if (_speed2D >= sprintThreshold) gait = 3;
        else if (_speed2D >= runThreshold) gait = 2;
        else if (_speed2D >= 0.01f) gait = 1;

        // 主要參數
        _animator.SetFloat(MoveSpeed, _speed2D);
        _animator.SetInteger(CurrentGait, gait);
        _animator.SetBool(IsGrounded, _isGrounded);
        _animator.SetBool(IsCrouching, _isCrouching);
        _animator.SetBool(IsWalking, _isWalking && !_isSprinting);
        _animator.SetBool(IsStopped, !hasInput);
        _animator.SetFloat(FallingDuration, _fallingDuration);

        // 輸入狀態
        _animator.SetBool(MovementInputHeld, hasInput);
        _animator.SetBool(MovementInputPressed, hasInput);
        _animator.SetBool(MovementInputTapped, false);

        // 固定值（簡化版不做 strafe / lean / look）
        _animator.SetFloat(IsStrafing, 0f);
        _animator.SetFloat(StrafeDirectionX, 0f);
        _animator.SetFloat(StrafeDirectionZ, 1f);
        _animator.SetFloat(ForwardStrafe, 1f);
        _animator.SetFloat(CameraRotationOffset, 0f);
        _animator.SetBool(IsTurningInPlace, false);
        _animator.SetBool(IsStarting, false);
        _animator.SetFloat(ShuffleDirectionX, 0f);
        _animator.SetFloat(ShuffleDirectionZ, 1f);
        _animator.SetFloat(LocomotionStartDirection, 0f);
        _animator.SetFloat(InclineAngle, 0f);
        _animator.SetFloat(LeanValue, 0f);
        _animator.SetFloat(HeadLookX, 0f);
        _animator.SetFloat(HeadLookY, 0f);
        _animator.SetFloat(BodyLookX, 0f);
        _animator.SetFloat(BodyLookY, 0f);
    }
}
