
using UnityEngine;

public class FloorArea : MonoBehaviour
{
    [Header("プレイヤー")]
    [SerializeField] private Transform player;

    [Header("ループ範囲")]
    [SerializeField] private float loopWidth = 10f;
    [SerializeField] private float loopDepth = 10f;

    [Header("ループ範囲の中心位置")]
    [SerializeField] private Vector3 loopCenter = Vector3.zero;

    void Update()
    {
        // プレイヤーのローカル座標を取得
        Vector3 localPos =
            transform.InverseTransformPoint(player.position);

        // ループ範囲の中心からの相対座標
        localPos -= loopCenter;

        // X方向のループ
        if (localPos.x > loopWidth / 2f)
        {
            localPos.x -= loopWidth;
        }
        else if (localPos.x < -loopWidth / 2f)
        {
            localPos.x += loopWidth;
        }

        // Z方向のループ
        if (localPos.z > loopDepth / 2f)
        {
            localPos.z -= loopDepth;
        }
        else if (localPos.z < -loopDepth / 2f)
        {
            localPos.z += loopDepth;
        }

        // 中心位置を戻す
        localPos += loopCenter;

        // ワールド座標に変換
        player.position =
            transform.TransformPoint(localPos);
    }

}
