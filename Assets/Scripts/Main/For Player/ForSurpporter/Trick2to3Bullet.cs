using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class Trick2to3Bullet : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(BulletDelete());
    }

    IEnumerator BulletDelete()
    {
        yield return new
        WaitForSeconds(2f);
        Destroy(gameObject);

    }
}
