using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    private Vector3 movementDirection;
    // Object Pool: mỗi lần lấy ra khỏi pool sẽ tự cất lại sau 5 giây
    void OnEnable()
    {
        ObjectPoolManager.ReleaseAfter(gameObject, 5f);
    }

    // Update is called once per frame
    void Update()
    {
        if(movementDirection == Vector3.zero) return;
        transform.position += movementDirection * Time.deltaTime;
    }

    public void SetMovementDirection(Vector3 direction)
    {
        movementDirection = direction;
    }
}
