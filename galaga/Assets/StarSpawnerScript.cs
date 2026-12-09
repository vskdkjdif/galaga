using System.Linq;
using UnityEngine;

public class StarSpawnerScript : MonoBehaviour
{
    public GameObject Star;

    public StarScript[] Stars;

    public float SpawnX;

    public float SpawnTimer = 0;

    public float SpawnRate;

    public StarScript StarScript;

    public float BonusSpawnRate;

    public int CurrentStarGlowLayer = 1;

    public float BlinkTimer;

    public float BlinkRate;


    void Update()
    {
        if (BlinkTimer >= BlinkRate)
        {
            BlinkTimer = 0;

           if(CurrentStarGlowLayer == 4)
            {
                CurrentStarGlowLayer = 1;
            }
            else
            {
                CurrentStarGlowLayer++;
            }
        }

        BlinkTimer += Time.deltaTime;

        BonusSpawnRate = ((1f / 1400f) * StarScript.CurrentLevelTest);
        if (StarScript.CurrentLevelTest > 15)
        {
            BonusSpawnRate = (1f / 1400f) * 15;
        }

        if (SpawnTimer >= SpawnRate - BonusSpawnRate)
        {
            Instantiate(Star, new Vector2(Random.Range(-SpawnX, SpawnX), 4.2f), Quaternion.identity);

            Stars = FindObjectsByType<StarScript>(); 
            print(Stars.Count());

            SpawnTimer = 0;
        }

        SpawnTimer += Time.deltaTime;
    }
}
