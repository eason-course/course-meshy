using UnityEngine;

/// <summary>
/// 角色切換器。按 Tab 循環切換角色。
/// 使用方式：掛在空物件上，把所有角色拖進 Characters 陣列，指定攝影機。
/// </summary>
public class CharacterSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject[] _characters;
    [SerializeField] private SimpleThirdPersonCamera _camera;

    private int _currentIndex;

    private void Awake()
    {
        if (_characters == null || _characters.Length == 0) return;

        // 先全部停用，確保所有角色的 Awake 都跑過但不會進 Update
        for (int i = 0; i < _characters.Length; i++)
        {
            _characters[i].SetActive(false);
        }
    }

    private void Start()
    {
        if (_characters == null || _characters.Length == 0) return;

        // 所有角色的 Awake 已完成，現在安全地指定攝影機再啟用
        _currentIndex = 0;
        AssignCamera(_characters[0]);
        _characters[0].SetActive(true);
        _camera.SetTarget(_characters[0].transform);
    }

    private void Update()
    {
        if (_characters == null || _characters.Length < 2) return;

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            SwitchToNext();
        }
    }

    private void SwitchToNext()
    {
        GameObject current = _characters[_currentIndex];
        Vector3 pos = current.transform.position;
        Quaternion rot = current.transform.rotation;

        current.SetActive(false);

        _currentIndex = (_currentIndex + 1) % _characters.Length;

        GameObject next = _characters[_currentIndex];
        next.transform.position = pos;
        next.transform.rotation = rot;
        AssignCamera(next);
        next.SetActive(true);

        _camera.SetTarget(next.transform);
    }

    private void AssignCamera(GameObject character)
    {
        var locomotion = character.GetComponent<SimpleLocomotionController>();
        if (locomotion != null)
        {
            locomotion.SetCamera(_camera);
        }
    }
}
