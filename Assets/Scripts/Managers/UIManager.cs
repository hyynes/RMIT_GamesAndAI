using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance { get; private set; }

    public Image fadePanel;
    public TextMeshProUGUI floorText;
    public GameObject attackInactiveControls;
    public GameObject attackActiveControls;
    public TextMeshProUGUI healthText;
    public GameObject gameOverText;

    public float fadeDuration = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
            Destroy(gameObject);
    }

    void Start()
    {
        TogglePanel(false);
        attackActiveControls.SetActive(false);
        gameOverText.SetActive(false);
    }

    public void ToggleControlsUI()
    {
        if (attackActiveControls.activeSelf)
        {
            attackActiveControls.SetActive(false);
            attackInactiveControls.SetActive(true);
        }
        else
        {
            attackActiveControls.SetActive(true);
            attackInactiveControls.SetActive(false);
        }
    }

    public void SetFloorText(int floor)
    {
        floorText.text = "Floor " + floor;
    }

    public void TogglePanel(bool toggle)
    {
        float endOpacity = toggle ? 1 : 0;
        StartCoroutine(FadeTo(endOpacity));
    }
    
    IEnumerator FadeTo(float targetAlpha)
    {
        Color color = fadePanel.color;
        float startAlpha = color.a;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / fadeDuration;

            color.a = Mathf.Lerp(startAlpha, targetAlpha, t);
            fadePanel.color = color;

            yield return null;
        }

        color.a = targetAlpha;
        fadePanel.color = color;
    }

    public void UpdateHealth(int health)
    {
        healthText.text = "Health: " + health;
    }

    public void ToggleGameOverScreen()
    {
        gameOverText.SetActive(true);
    }
}
