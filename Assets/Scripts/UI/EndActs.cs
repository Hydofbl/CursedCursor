using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// What Hansette does in the last two windows. Lost: she carries the cards off while the player looks.
// Won: the virus is not deleted, she takes her own picture and leaves. The buttons work from the start.
public sealed class EndActs : MonoBehaviour
{
    // Seconds until the last window has counted its coins, and from then until she takes her picture.
    private const float NumbersDone = .56f, LookTime = 1.5f;
    private RectTransform _hand;
    private Image _handView;
    private bool _skip;
    private float _age;

    internal static EndActs On(RectTransform root) => root.gameObject.AddComponent<EndActs>();

    private void Update()
    {
        _age += Time.unscaledDeltaTime;
        if (Juice.Motion <= 0f || _age > .3f && Input.GetMouseButtonDown(0)) _skip = true;
    }

    private void Awake()
    {
        _skip = Juice.Motion <= 0f;
        _handView = UiKit.Picture(transform, "Hand", 1200, 0, 100, 100, DesktopHand.Art("arrow"));
        _hand = _handView.rectTransform;
        _hand.gameObject.SetActive(false);
    }

    private IEnumerator Hold(float seconds)
    {
        for (float t = 0f; t < seconds && !_skip; t += Time.unscaledDeltaTime) yield return null;
    }

    // Hands and windows move in steps, never in a glide.
    private IEnumerator Walk(Vector2 to, int steps, RectTransform carried = null, Vector2 grip = default)
    {
        Vector2 from = _hand.anchoredPosition;
        for (int i = 1; i <= steps; i++)
        {
            _hand.anchoredPosition = Vector2.Lerp(from, to, _skip ? 1f : (float)i / steps);
            if (carried) carried.anchoredPosition = _hand.anchoredPosition - grip;
            yield return Hold(.06f);
        }
    }

    private void Fist(bool closed)
    {
        _handView.sprite = DesktopHand.Art(closed ? "move" : "arrow");
        if (!_skip) Sfx.Play(Sound.Tick, .3f, closed ? 1.3f : .8f, 0f, true);
    }

    // Pulls at something and comes back to where it was.
    private IEnumerator Tug(int times, float reach, RectTransform held)
    {
        Vector2 hand = _hand.anchoredPosition, home = held ? held.anchoredPosition : default;
        for (int i = 0; i < times; i++)
        {
            _hand.anchoredPosition = hand + Vector2.right * reach;
            if (held) held.anchoredPosition = home + Vector2.right * reach;
            if (!_skip) Sfx.Play(Sound.Tick, .3f, .7f + .1f * i, 0f, true);
            yield return Hold(.09f);
            _hand.anchoredPosition = hand;
            if (held) held.anchoredPosition = home;
            yield return Hold(.119f);
        }
    }

    // The first three cards one by one, the rest in one armful. The coins do not move, however hard she pulls.
    internal void Take(List<RectTransform> cards, Vector2 pile, Vector2 coin, TMP_Text count) => StartCoroutine(Taking(cards, pile, coin, count));

    private IEnumerator Taking(List<RectTransform> cards, Vector2 pile, Vector2 coin, TMP_Text count)
    {
        var homes = new Vector2[cards.Count];
        for (int i = 0; i < cards.Count; i++)
        {
            homes[i] = cards[i].anchoredPosition;
            cards[i].anchoredPosition = pile + Vector2.right * (Mathf.Min(i, 6) * 32f);
            cards[i].localScale = Vector3.one * .72f;
            cards[i].localRotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? -5f : 4f);
        }
        void Drop(int i)
        {
            cards[i].anchoredPosition = homes[i];
            cards[i].localScale = Vector3.one;
            cards[i].localRotation = Quaternion.identity;
            Springy.Add(cards[i], 0f).Knock(1.6f);
        }
        void Count(int taken) => count.text = Localization.Format("gameover.cards", taken);
        // Without cards the window has its own sentence there.
        if (cards.Count > 0) Count(0);
        yield return Hold(.4f);
        _hand.gameObject.SetActive(true);
        _hand.SetAsLastSibling();
        var grip = new Vector2(26f, -34f);
        for (int i = 0; i < cards.Count; i++)
        {
            Fist(false);
            yield return Walk(cards[i].anchoredPosition + grip, i == 0 ? 4 : 2);
            Fist(true);
            yield return Hold(.06f);
            if (i == 3)
            {
                // Enough politeness.
                for (int k = 1; k <= 4; k++)
                {
                    for (int n = i; n < cards.Count; n++) cards[n].anchoredPosition = Vector2.Lerp(cards[n].anchoredPosition, homes[n], _skip ? 1f : k / 4f);
                    _hand.anchoredPosition = cards[i].anchoredPosition + grip;
                    yield return Hold(.06f);
                }
                for (int n = i; n < cards.Count; n++) Drop(n);
                Count(cards.Count);
                break;
            }
            yield return Walk(homes[i] + grip, 5, cards[i], grip);
            Drop(i);
            Count(i + 1);
            if (!_skip) Sfx.Play(Sound.Tick, .3f, 1f + .15f * i);
            yield return Hold(.119f);
        }
        for (int visit = 0; visit < 2 && !_skip; visit++)
        {
            Fist(false);
            // Beside the coin, so it can be seen staying where it is.
            yield return Walk(coin + new Vector2(-58f, -30f), 5);
            Fist(true);
            yield return Tug(2 - visit, visit == 0 ? -16f : -8f, null);
            yield return Hold(.238f);
            Fist(false);
            yield return Hold(.119f);
            yield return Walk(new Vector2(1120f, coin.y - 120f), 6);
            if (visit == 0) yield return Hold(6f);
        }
        _hand.gameObject.SetActive(false);
    }

    // photo: where the player's own picture belongs. The bar gets stuck, because there is nothing to delete.
    internal void Leave(RectTransform face, Vector2 photo, RectTransform bar, TMP_Text percent, TMP_Text caption) =>
        StartCoroutine(Leaving(face, photo, bar, percent, caption));

    private IEnumerator Leaving(RectTransform face, Vector2 photo, RectTransform bar, TMP_Text percent, TMP_Text caption)
    {
        float full = bar.sizeDelta.x;
        void Fill(int share)
        {
            bar.sizeDelta = new Vector2(full * share / 100f, bar.sizeDelta.y);
            percent.text = Localization.Format("hud.percent", share);
        }
        foreach (int share in new[] { 0, 41, 86, 99 })
        {
            Fill(share);
            if (!_skip) Sfx.Play(Sound.Tick, .3f, .8f + share * .004f);
            yield return Hold(.119f);
        }
        // First the numbers, and time to read them. They stand to the right, so she leaves to the left.
        yield return Hold(NumbersDone + LookTime - .476f);
        var grip = new Vector2(-120f, -40f);
        _hand.anchoredPosition = new Vector2(-1200f, photo.y - 120f);
        _hand.gameObject.SetActive(true);
        face.SetAsLastSibling();
        _hand.SetAsLastSibling();
        yield return Walk(photo + grip, 6);
        Fist(true);
        yield return Tug(2, -16f, face);
        // Out of the frame, over the window and off the screen.
        yield return Walk(new Vector2(-1240f, photo.y + grip.y - 30f), 6, face, grip);
        face.gameObject.SetActive(false);
        _hand.gameObject.SetActive(false);
        yield return Hold(.2f);
        Fill(100);
        caption.text = Localization.Get("result.last");
        if (!_skip) Sfx.Play(Sound.Bought, .35f, 1.2f);
        yield return Hold(.476f);
        var art = Resources.Load<RecoveryArt>("RecoveryArt");
        if (art && art.Photo)
        {
            var print = UiKit.Picture(transform, "Photo", photo.x, photo.y, 310, 310, art.Photo).rectTransform;
            var drop = new Spring { Value = _skip ? 0f : 1f };
            var turn = new Spring { Value = _skip ? 0f : 6f };
            if (!_skip) Sfx.Play(Sound.Thud, .4f, 1.2f);
            for (float t = 0f; t < .9f && !_skip; t += Time.unscaledDeltaTime)
            {
                float dt = Mathf.Min(Time.unscaledDeltaTime, .034f);
                print.localScale = Vector3.one * (1f + .3f * Mathf.Max(-.2f, drop.Step(0f, 5f, .35f, dt)));
                print.localRotation = Quaternion.Euler(0f, 0f, turn.Step(0f, 5f, .35f, dt));
                if (t > .4f) WallAnswer.All();
                yield return null;
            }
            print.localScale = Vector3.one;
            print.localRotation = Quaternion.identity;
        }
        WallAnswer.All();
    }
}
