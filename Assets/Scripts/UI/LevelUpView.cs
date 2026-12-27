using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class LevelUpView : MonoBehaviour
{
    public TMP_Text Heading;
    public TMP_Text Subtitle;
    public UpgradeCardView Template;

    private readonly List<UpgradeCardView> _cards = new();
    private int _selection = -1;

    public void Show(string heading, string subtitle, List<UpgradeCard> cards)
    {
        Heading.text = heading;
        Subtitle.text = subtitle;
        _selection = -1;
        gameObject.SetActive(true);
        while (_cards.Count < cards.Count)
        {
            int index = _cards.Count;
            var card = index == 0 ? Template : Instantiate(Template, Template.transform.parent);
            card.Button.onClick.AddListener(() =>
            {
                if (_selection == -1) _selection = index;
            });
            _cards.Add(card);
        }
        for (int i = 0; i < _cards.Count; i++)
        {
            _cards[i].gameObject.SetActive(i < cards.Count);
            if (i < cards.Count) _cards[i].Bind(cards[i]);
        }

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    public bool TryTakeChoice(out int index)
    {
        index = _selection;
        _selection = -1;
        return index >= 0;
    }
}
