using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HeartDisplay : MonoBehaviour
{
    [Header("Assign")]
    [SerializeField] private HealthSystem playerHealth;
    [SerializeField] private Image heartPrefab;
    [SerializeField] private Transform heartsParent;

    [Header("Sprites")]
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    private readonly List<Image> hearts = new List<Image>();
    private int lastMax = -1;
    private int lastCurrent = -1;

    private void Start()
    {
        if (playerHealth == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) playerHealth = p.GetComponent<HealthSystem>();
        }

        BuildIfNeeded(true);
        Refresh(true);
    }

    private void Update()
    {
        BuildIfNeeded(false);
        Refresh(false);
    }

    private void BuildIfNeeded(bool force)
    {
        if (playerHealth == null || heartPrefab == null || heartsParent == null) return;

        int max = playerHealth.GetMaxHealth();

        if (!force && max == lastMax) return;

        for (int i = heartsParent.childCount - 1; i >= 0; i--)
            Destroy(heartsParent.GetChild(i).gameObject);

        hearts.Clear();

        for (int i = 0; i < max; i++)
        {
            Image h = Instantiate(heartPrefab, heartsParent);
            h.sprite = fullHeart;
            hearts.Add(h);
        }

        lastMax = max;
        lastCurrent = -1;
    }

    private void Refresh(bool force)
    {
        if (playerHealth == null) return;

        int current = playerHealth.GetCurrentHealth();

        if (!force && current == lastCurrent) return;

        for (int i = 0; i < hearts.Count; i++)
        {
            bool isFull = i < current;
            hearts[i].sprite = isFull ? fullHeart : emptyHeart;
        }

        lastCurrent = current;
    }
}