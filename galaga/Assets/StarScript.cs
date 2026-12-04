using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class StarScript : MonoBehaviour
{
    SpriteRenderer SpriteRenderer;
    public float MoveSpeed;

    public float BlinkTimer;

    public float BlinkRate;

    void Start()
    {
        BlinkTimer = Random.Range(0, BlinkRate);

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
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        GetComponent<Rigidbody2D>().linearVelocityY = MoveSpeed;
    }

    void Update()
    {
        if(BlinkTimer >= BlinkRate)
        {
            BlinkTimer = 0;

            float Transparency = SpriteRenderer.color.a;

            SpriteRenderer.color = new Color(SpriteRenderer.color.r, SpriteRenderer.color.g, SpriteRenderer.color.b, Transparency * -1);
        }

        BlinkTimer += Time.deltaTime;
    }
}
