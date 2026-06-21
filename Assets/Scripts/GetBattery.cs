using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GetBattery : MonoBehaviour
{
    public static int score = 0;
    public TextMeshProUGUI text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        text.text = $"СОБРАНО: {score}";
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("OneBattery"))
        {
            score++;
            Destroy(collision.gameObject);
        }
    }
}
