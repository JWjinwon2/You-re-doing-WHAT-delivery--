using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TutorialDeliveryBehavior : MonoBehaviour
{
    public GameObject[] buttons;

    public List<bool> isEnabled = new List<bool>();

    private List<int> deliveryList = new List<int>();

    private GameObject ui;
    private ShowDrop sd;

    private GameObject gm;
    private TutorialGameManager gameManager;

    public AudioClip on;
    public AudioClip off;
    public AudioClip lost;

    void Awake()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            isEnabled.Add(false);
        }
        ChangeSlots();

        ui = GameObject.FindGameObjectWithTag("UIController");
        sd = ui.GetComponent<ShowDrop>();

        gm = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = gm.GetComponent<TutorialGameManager>();
    }

    void Update()
    {
        if (gameManager.isButton)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

                RaycastHit2D onButton = Physics2D.Raycast(pos, Vector2.zero);

                if (onButton.collider != null)
                {
                    if (buttons.Contains(onButton.collider.gameObject))
                    {
                        int index = Array.IndexOf(buttons, onButton.collider.gameObject);
                        SpriteRenderer sr = onButton.collider.gameObject.GetComponent<SpriteRenderer>();
                        if (isEnabled[index])
                        {
                            SoundManager.instance.PlaySoundClip(off, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                            isEnabled[index] = false;
                        }
                        else
                        {
                            SoundManager.instance.PlaySoundClip(on, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
                            isEnabled[index] = true;
                        }
                    }
                }
            }

            for (int i = 0; i < isEnabled.Count; i++)
            {
                SpriteRenderer sr = buttons[i].GetComponent<SpriteRenderer>();
                if (isEnabled[i])
                {
                    sr.color = new Color32(0, 255, 0, 255);
                }
                else
                {
                    sr.color = Color.white;
                }
            }
        }
    }

    public void ChangeSlots()
    {
        deliveryList.Clear();

        while (deliveryList.Count < 11)
        {
            int delivery = UnityEngine.Random.Range(0, 11);

            if (!deliveryList.Contains(delivery))
            {
                deliveryList.Add(delivery);
            }
        }

        for (int i = 0; i < 11; i++)
        {
            buttons[i].transform.position = new Vector3(-7.5f + 1.5f * deliveryList[i], buttons[i].transform.position.y, buttons[i].transform.position.z);
        }
    }

    public void LoseOneItem()
    {
        List<int> enabledItems = new List<int>();
        for (int i = 0; i < 11; i++)
        {
            if (isEnabled[i])
            {
                enabledItems.Add(i);
            }
        }

        if (enabledItems.Count > 0)
        {
            SoundManager.instance.PlaySoundClip(lost, transform, SoundManager.instance.masterVol * SoundManager.instance.soundVol);
            int one = UnityEngine.Random.Range(0, enabledItems.Count);
            isEnabled[enabledItems[one]] = false;
            sd.Show();
        }
    }
}
