using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text ammoText;

    void Update()
    {
        livesText.text = "Lives x " + GameInstance.Instance.GetLives();
        levelText.text = "Level: " + GameInstance.Instance.GetLevel();
        ammoText.text = "Ammo: " + GameInstance.Instance.GetAmmo();
    }
}
