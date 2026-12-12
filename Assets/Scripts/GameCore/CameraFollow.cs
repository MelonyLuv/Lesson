
using Player;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;

    private Transform _player;

    private void Start()
    {
        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth != null)
        {
            _player = playerHealth.transform;
        }
        else
        {
            Debug.LogError("PlayerHealth не найден!");
        }
    }

    private void LateUpdate()
    {
        if (_player == null) return;

        Vector3 targetPosition = new Vector3(
            _player.position.x,
            _player.position.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            _speed * Time.deltaTime
        );
    }
}
