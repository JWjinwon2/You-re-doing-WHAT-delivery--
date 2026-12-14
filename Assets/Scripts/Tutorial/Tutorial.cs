using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Tutorial : MonoBehaviour
{
    private string sentence1 = "Hey there! Welcome to the tutorial.\r\n(Press F to continue.)";
    private string sentence2 = "I'll guide you through the basics of the game.";
    private string sentence3 = "So, lets start with the jump. Press Space to jump.";
    private string sentence4 = "You can double jump too!";
    private string sentence5 = "Well done. Next up is the delivery system.";
    private string sentence6 = "You can pick items that you want to deliver by clicking it in the bottom bar.";
    private string sentence7 = "Check the items below \"N E X T\" and pick them.";
    private string sentence8 = "There are five total, and you need to get them correctly before reaching the house.";
    private string sentence9 = "That's the end for the delivery system. Let's check the obstacles.";
    private string sentence10 = "There are five kinds of obstacles: Balloons, Birds, Cones, Barricades and Cars.";
    private string sentence11 = "Balloons are bouncy and they pop whenever you touch them. Wait for them to spawn and touch it.";
    private string sentence12 = "Birds fly like the balloons and they disappear when you touch them except from behind.";
    private string sentence13 = "Cones are mostly solid but they break when you step on it.";
    private string sentence14 = "Barricades and cars are both solid obstacles. Cars are bigger.";
    private string sentence15 = "..If you didn't notice yet, when you crash into obstacles in high speed, you lose one of your delivery items.";
    private string sentence16 = "So you need to check the item that you lost, and pick it again to deliver it.";
    private string sentence17 = "Great job! You're halfway there. Next up are your abillities.";
    private string sentence18 = "Abillities help you out during the game.";
    private string sentence19 = "Press A to use Dash. You can use it to recover speed from crashes or just to go faster.";
    private string sentence20 = "Press S to use Clear. You can clear all the obstacles on screen, and stop them from spawning for five seconds.";
    private string sentence21 = "..Wait, I think I see a house over there. Pick the items before reaching it.";
    private string sentence22 = "Congrats, that's your first delivery!(Maybe)";
    private string sentence23 = "The arrangement of the items on the bottom bar change when you finish a delivery.";
    private string sentence24 = "Check your new rating on the top left screen.";

    private TextMeshProUGUI tutor;

    private int next;

    private List<string> sentences = new List<string>();

    private GameObject gm;
    private TutorialGameManager gameManager;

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
        sentences.Add(sentence12);
        sentences.Add(sentence13);
        sentences.Add(sentence14);
        sentences.Add(sentence15);
        sentences.Add(sentence16);
        sentences.Add(sentence17);
        sentences.Add(sentence18);
        sentences.Add(sentence19);
        sentences.Add(sentence20);
        sentences.Add(sentence21);
        sentences.Add(sentence22);
        sentences.Add(sentence23);
        sentences.Add(sentence24);

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();
    }

    void Update()
    {
        if (gameManager.isTutorial)
        {
            tutor.text = sentences[next - 1];

            if (Input.GetKeyDown(KeyCode.F))
            {
                if (next < 24)
                {
                    next += 1;
                }
                else
                {
                    SceneManager.LoadScene("HowToPlay2");
                }
            }

            if (next == 3)
            {
                gameManager.isJump = true;
            }
            if (next == 6)
            {
                gameManager.isButton = true;
            }
            if (next == 11)
            {
                gameManager.isObstacle = true;
                gameManager.isBalloon = true;
            }
            if (next == 12)
            {
                gameManager.isBalloon = false;
                gameManager.isBird = true;
            }
            if (next == 13)
            {
                gameManager.isBird = false;
                gameManager.isCone = true;
            }
            if (next == 14)
            {
                gameManager.isCone= false;
                gameManager.isBarricadeCar = true;
            }
            if (next == 15)
            {
                gameManager.isBarricadeCar= false;
                gameManager.isObstacle = false;
            }
            if (next == 19)
            {
                gameManager.isA = true;
            }
            if (next == 20)
            {
                gameManager.isS = true;
            }
            if (next == 21)
            {
                gameManager.isHome = true;
            }
        }
    }
}
