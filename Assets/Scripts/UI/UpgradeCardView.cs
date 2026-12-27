using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeCardView : MonoBehaviour
{
    public Button Button;
    public TMP_Text Label;
    public TMP_Text Title;
    public TMP_Text Description;
    public Image Icon;

    public void Bind(UpgradeCard card)
    {
        Label.text = card.Label;
        Title.text = card.Title;
        Description.text = card.Description;
        Icon.sprite = card.Icon;
        Icon.gameObject.SetActive(card.Icon != null);
    }
}
