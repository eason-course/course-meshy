using UnityEngine;

/// <summary>
/// 簡易第三人稱攝影機。掛在攝影機物件上，Inspector 指定要跟隨的角色。
/// </summary>
public class SimpleThirdPersonCamera : MonoBehaviour
{
    [Header("跟隨目標")]
    [SerializeField] private Transform _target;
    [SerializeField] private float _heightOffset = 1.5f;

    [Header("攝影機參數")]
    [SerializeField] private float _mouseSensitivity = 5f;
    [SerializeField] private float _distance = 5f;
    [SerializeField] private Vector2 _tiltBounds = new Vector2(-10f, 45f);
    [SerializeField] private float _followSmoothing = 10f;

    [Header("游標")]
    [SerializeField] private bool _hideCursor = true;

    private float _rotX;
    private float _rotY;

    private void Start()
    {
        if (_hideCursor)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        if (_target != null)
        {
            _rotY = _target.eulerAngles.y;
        }
    }

    private void LateUpdate()
    {
        if (_target == null) return;

        _rotY += Input.GetAxis("Mouse X") * _mouseSensitivity;
        _rotX -= Input.GetAxis("Mouse Y") * _mouseSensitivity;
        _rotX = Mathf.Clamp(_rotX, _tiltBounds.x, _tiltBounds.y);

        Quaternion rotation = Quaternion.Euler(_rotX, _rotY, 0f);
        Vector3 targetPos = _target.position + Vector3.up * _heightOffset;
        Vector3 desiredPos = targetPos + rotation * new Vector3(0f, 0f, -_distance);

        transform.position = Vector3.Lerp(transform.position, desiredPos, _followSmoothing * Time.deltaTime);
        transform.LookAt(targetPos);
    }

    /// <summary>
    /// 切換跟隨目標。
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        _target = newTarget;
    }

    /// <summary>
    /// 取得攝影機前方（Y 歸零、正規化）。
    /// </summary>
    public Vector3 GetForwardZeroedY()
    {
        return new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
    }

    /// <summary>
    /// 取得攝影機右方（Y 歸零、正規化）。
    /// </summary>
    public Vector3 GetRightZeroedY()
    {
        return new Vector3(transform.right.x, 0f, transform.right.z).normalized;
    }
}
