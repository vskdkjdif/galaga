using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class StarScript : MonoBehaviour
{
    SpriteRenderer SpriteRenderer;
    public float MoveSpeed;

    public float BonusMoveSpeed;

    public int CurrentLevelTest;

    public StarSpawnerScript StarSpawnerScript;

    public int GlowLayer1;

    public int GlowLayer2;

    void Start()
    {
        StarSpawnerScript = FindAnyObjectByType<StarSpawnerScript>();

        SpriteRenderer = GetComponent<SpriteRenderer>();

        float RandomColorFloat = Random.Range(0f, 1f);

        int RandomNumber = Random.Range(0, 3);
        if(RandomNumber == 0)
        {
            SpriteRenderer.color = new Color(RandomColorFloat, Random.Range(0, 2), Random.Range(0, 2));
        }
        if(RandomNumber == 1)
        {
            SpriteRenderer.color = new Color(Random.Range(0, 2), RandomColorFloat, Random.Range(0, 2));
        }
        if(RandomNumber == 2)
        {
            SpriteRenderer.color = new Color(Random.Range(0, 2), Random.Range(0, 2), RandomColorFloat);
        }

        GlowLayer1 = Random.Range(1, 5);

        if(GlowLayer1 == 4)
        {
            GlowLayer2 = 1;
        }
        else
        {
            GlowLayer2 = GlowLayer1 + 1;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().linearVelocityY = MoveSpeed - BonusMoveSpeed;
    }

    void Update()
    {
        BonusMoveSpeed = (1f / 6f) * CurrentLevelTest;
        if (CurrentLevelTest > 15)
        {
            BonusMoveSpeed = (1f / 6f) * 15;
        }

       if(StarSpawnerScript.CurrentStarGlowLayer == GlowLayer1 || StarSpawnerScript.CurrentStarGlowLayer == GlowLayer2)
        {
            SpriteRenderer.color = new Color(SpriteRenderer.color.r, SpriteRenderer.color.g, SpriteRenderer.color.b, 1);
        }
        else
        {
            SpriteRenderer.color = new Color(SpriteRenderer.color.r, SpriteRenderer.color.g, SpriteRenderer.color.b, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("StarOffscreen"))
        {
            Destroy(gameObject);
        }
    }
}
