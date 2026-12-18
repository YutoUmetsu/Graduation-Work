
using UnityEngine;

public class FloorArea : MonoBehaviour
{
    [Header("戻す対象")]
    [SerializeField] private Transform target;

    [Header("戻す位置")]
    [SerializeField] private Transform returnPosition;

    [Header("床の範囲")]
    [SerializeField]
    private Vector2 floorSize =
        new Vector2(20f, 20f);

    void Update()
    {
        CheckArea();
    }

    void CheckArea()
    {
        Vector3 localPos =
            transform.InverseTransformPoint(target.position);

        // 床の範囲外か判定
        if (Mathf.Abs(localPos.x) > floorSize.x / 2f ||
            Mathf.Abs(localPos.z) > floorSize.y / 2f)
        {
            // 指定位置に戻す
            target.position = new Vector3(returnPosition.position.x,returnPosition.position.y + 0.5f,returnPosition.position.z);
        }
    }
}
