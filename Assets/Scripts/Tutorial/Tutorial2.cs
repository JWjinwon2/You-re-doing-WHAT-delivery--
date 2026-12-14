using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Tutorial2 : MonoBehaviour
{
    private string sentence1 = "You get rated by how well you delivered the items.";

    private string sentence2 = "Here's the list.\r\n\r\nIf you delivered the right item, you get +0.2.\r\nIf you delivered the wrong item, you get -0.1.\r\nIf you fail to deliver an item, you get -0.2.";
    private string sentence3 = "If your rating is higher than 4.0, your customers have high expectations on you.\r\n\r\nSo if you are higher than 4.0, and you deliver the wrong item, you get -0.2.\r\n\r\nAnd if you fail to deliver an item, you get -0.5.";
    private string sentence4 = "You also get rated by how fast you delivered the items.\r\n";
    private string sentence5 = "Here's the list.\r\n\r\nunder 10 seconds: +0.2\r\n10-12 seconds:  -0.2\r\n12-15 seconds: -0.5\r\nabove 15 seconds: -1.0\r\n";
    private string sentence6 = "Finally, I'll tell you the score system.";
    private string sentence7 = "Your score depends on how well, and fast you deliver the items.";
    private string sentence8 = "Here's the list.\r\n\r\nScore: 10 x (time bonus) x (rating bonus) + (perfect combo bonus)\r\n\r\nTime bonus\r\nunder 10 seconds: 1.5\r\n10-12 seconds:  1.0\r\n12-15 seconds: 0.8\r\nabove 15 seconds: -0.5\r\n\r\nRating bonus\r\n4.0 or more: 1.5\r\nelse: 1.0\r\n\r\nPerfect combo bonus: You get them by delivering perfectly(all five items), in a row.\r\n10 x (combo) + 90";
    private string sentence9 = "The game ends when your rating goes under 2.0.";
    private string sentence10 = "And... You can use ESC if you want to pause and go to the menu, or restart. But you can't go back to the game you were playing on, due to cheating possibilities.";
    private string sentence11 = "That's all for now, now deliver 'em all! ";

    private TextMeshProUGUI tutor;

    private int next;

    private List<string> sentences = new List<string>();

    void Awake()
    {
        tutor = GetComponent<TextMeshProUGUI>();
        tutor.text = "";
        next = 1;

        sentences.Add(sentence1);
        sentences.Add(sentence2);
        sentences.Add(sentence3);
        sentences.Add(sentence4);
        sentences.Add(sentence5);
        sentences.Add(sentence6);
        sentences.Add(sentence7);
        sentences.Add(sentence8);
        sentences.Add(sentence9);
        sentences.Add(sentence10);
        sentences.Add(sentence11);
    }

    void Update()
    {
        tutor.text = sentences[next - 1];

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (next < 11)
            {
                next += 1;
            }
            else
            {
                SceneManager.LoadScene("Main");
            }
        }
    }
}
