
using UnityEngine;

public class PlayerFloorLoop : MonoBehaviour
{
    [Header("プレイヤー")]
    [SerializeField] private Transform player;

    [Header("床の範囲")]
    [SerializeField] private float floorWidth = 20f;
    [SerializeField] private float floorDepth = 20f;

    void Update()
    {
        Vector3 localPos =
            transform.InverseTransformPoint(player.position);

        // X方向のループ
        if (localPos.x > floorWidth / 2f)
        {
            localPos.x -= floorWidth;
        }
        else if (localPos.x < -floorWidth / 2f)
        {
            localPos.x += floorWidth;
        }

        // Z方向のループ
        if (localPos.z > floorDepth / 2f)
        {
            localPos.z -= floorDepth;
        }
        else if (localPos.z < -floorDepth / 2f)
        {
            localPos.z += floorDepth;
        }

        // ワールド座標に戻す
        player.position =
            transform.TransformPoint(localPos);
    }
}
