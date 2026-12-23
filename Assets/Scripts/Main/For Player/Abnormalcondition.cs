using UnityEngine;

public class Abnormalcondition : MonoBehaviour
{
    PlayerHp player;
    public static float PoisonTime;
    public static int PoisonDamegeNum;

    public static float PoisonInterval;
    private float PoisonCount;

    void Start()
    {
        player = FindObjectOfType<PlayerHp>();
    }

    // Update is called once per frame
    void Update()
    {
        PoisonDamege();
    }

    private void PoisonDamege() //“Åƒ_ƒ[ƒW
    {
        if(PoisonTime > 0)
        {
            PoisonTime -= Time.deltaTime;
            PoisonCount += Time.deltaTime;
            if(PoisonCount >= PoisonInterval)
            {
                PoisonCount -= PoisonInterval;
                player.TakeDamage(PoisonDamegeNum,gameObject);
            }

            if(PoisonTime <= 0)
            {
                PoisonDamegeNum = 0;
            }
        }
        
    }



}
