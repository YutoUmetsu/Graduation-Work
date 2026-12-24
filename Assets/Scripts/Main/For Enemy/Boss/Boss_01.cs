using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Boss_01 : MonoBehaviour
{
    PlayerMove player;
    [SerializeField]
    private List<Material> mat;

    [SerializeField]
    private GameObject Tentacle;

    private int TentacleNum = 2;

    [SerializeField]
    private GameObject Prediction;

    [SerializeField]
    private GameObject AnchorObject;
    public bool AnchorReverse;

    [SerializeField]
    private List<GameObject> CloneAnchors = new List<GameObject>();

    [SerializeField]
    private GameObject RoteObject;

    [SerializeField]
    private GameObject RudderObject;

    public bool RudderReverse;

    [SerializeField]
    private List<GameObject> CloneRudder = new List<GameObject>();


    MeshRenderer Mes;

    [SerializeField]
    private float PatternTime = 8;
    private float PatternCount;

    [SerializeField]
    private int PatternIndex = 0;

    [SerializeField]
    private int MyExp;

    void Start()
    {
        player = FindObjectOfType<PlayerMove>();
        Mes = GetComponent<MeshRenderer>();

    }

    // Update is called once per frame
    void Update()
    {
        PatternCount -= Time.deltaTime;
        if (PatternCount < 0)
        {
            PatternIndex = Random.Range(0, 3);
            PatternCount = PatternTime;
            switch (PatternIndex)
            {
                case 0:
                    StartCoroutine(Tentacle4Attack());
                    break;
                case 1:
                        StartCoroutine(AnchorShot());
                    break;
                case 2:
                    StartCoroutine(RudderShot());
                    break;

            }
        }
    }

    void EyeColor()
    {
        int RamdmNum = Random.Range(0, 3);
        Mes.material = mat[RamdmNum];
        switch (RamdmNum)
        {
            case 0:
                //‚P•ªŠÔŽó‚¯‚éƒ_ƒ[ƒW‚ª‚R‚O“ã¸‚·‚é
                break;
            case 1:
                //‚P•ªŠÔ–ˆ•b‚Qƒ_ƒ[ƒW‚ÌŒp‘±ƒ_ƒ[ƒW‚ðŽó‚¯‚é
                break;
            case 2:
                //‚S‚O•bŠÔƒvƒŒƒCƒ„[‚ÌˆÚ“®‘€ìiã‰º¶‰Ej‚ð”½“]‚³‚¹‚é
                break;
        }
    }

    IEnumerator Tentacle4Attack()
    {
        Instantiate(Tentacle, player.transform.position, Quaternion.identity);
        Instantiate(Tentacle, player.transform.position + Vector3.forward * 3, Quaternion.identity);
        Instantiate(Tentacle, player.transform.position + Vector3.right * 2 + Vector3.back * 2, Quaternion.identity);
        Instantiate(Tentacle, player.transform.position + Vector3.left * 2 + Vector3.back * 2, Quaternion.identity);

        yield return new WaitForSeconds(3f);
        if(TentacleNum > 0)
        {
            TentacleNum--;
            StartCoroutine(Tentacle4Attack());
        }
        else
        {
            TentacleNum = 2;
        }
    }

    IEnumerator AnchorShot()
    {

        Prediction.SetActive(true);
        yield return new WaitForSeconds(2f);

        Prediction.SetActive(false);
        for (int i = 0; i < 4; i++)
        {
            GameObject tmp = Instantiate(AnchorObject, transform.position, transform.rotation * Quaternion.Euler(0, 45 + (90 * i), 0));
            tmp.transform.parent = RoteObject.transform;
            CloneAnchors.Add(tmp);
        }
        yield return new WaitForSeconds(5f);
        AnchorReverse = true;
        StartCoroutine(OnAnchorReverse());
    }
    IEnumerator OnAnchorReverse()
    {
        float step = 2;
        float count = 0;
        while (count < step)
        {
            count += Time.deltaTime / step;
            RoteObject.transform.rotation = Quaternion.Euler(0, 360 * count, 0);
            yield return null;
        }
        AnchorReverse = false;
        CloneAnchors.Clear();
        RoteObject.transform.rotation = Quaternion.identity;

    }
    IEnumerator RudderShot()
    {
        for (int i = 0; i < 6; i++)
        {
            GameObject tmp = Instantiate(RudderObject, transform.position, transform.rotation * Quaternion.Euler(0, 60 * i, 0));
            tmp.transform.parent = RoteObject.transform;
            CloneRudder.Add(tmp);
        }
        yield return new WaitForSeconds(2f);
        RudderReverse = true;
        StartCoroutine(OnRudderReverse());
    }
    IEnumerator OnRudderReverse()
    {
        float step = 3;
        float count = 0;
        while (count < 10)
        {
            count += Time.deltaTime;
            RoteObject.transform.rotation *= Quaternion.Euler(0, -360 * Time.deltaTime / step, 0);
            yield return null;
        }
        RudderReverse = false;
        CloneAnchors.Clear();
        RoteObject.transform.rotation = Quaternion.identity;
    }
}

