using UnityEngine;
using UnityEngine.UI;

public class StageHud : MonoBehaviour
{
    [SerializeField] HologramController holo;
    [SerializeField] EnemyController enemy;
    [SerializeField] PressurePlate blue;
    [SerializeField] PressurePlate amber;
    [SerializeField] Door door;
    [SerializeField] Transform player;

    static readonly Color Panel = new(.047f, .1f, .167f, .98f);
    static readonly Color Cyan = new(.22f, .95f, 1);
    static readonly Color Gold = new(1, .74f, .26f);
    static readonly Color Soft = new(.73f, .83f, .89f);
    Font font;
    RectTransform start, game, result;
    Text record, projection, state, hint, outcome, detail;
    Image meter;

    RectTransform Box(Transform parent, string label, Vector2 anchor, float x, float y, float w, float h)
    {
        var rect = new GameObject(label, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
        return rect;
    }

    Image Block(Transform parent, Color color, Vector2 anchor, float x, float y, float w, float h)
    {
        var image = Box(parent, "Panel", anchor, x, y, w, h).gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    Text Label(Transform parent, string value, float x, float y, int size, Color color, float width = 480)
    {
        var rect = Box(parent, "Label", Vector2.up, x, -y, width, size * 1.6f);
        var label = rect.gameObject.AddComponent<Text>();
        label.font = font;
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleLeft;
        label.color = color;
        label.text = value;
        return label;
    }

    void Awake()
    {
        font = Font.CreateDynamicFontFromOSFont(new[] { "Yu Gothic UI", "Meiryo", "MS Gothic",
            "Hiragino Sans", "Noto Sans CJK JP", "Arial" }, 32);
        var canvas = new GameObject("Interface", typeof(Canvas), typeof(CanvasScaler));
        canvas.transform.SetParent(transform, false);
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scale = canvas.GetComponent<CanvasScaler>();
        scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution = new Vector2(1600, 900);
        scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        Transform root = canvas.transform;
        Vector2 middle = Vector2.one * .5f;
        start = Block(root, Panel, new Vector2(0, .5f), 54, 0, 560, 660).rectTransform;
        Block(start, Cyan, Vector2.up, 0, 0, 105, 6);
        Label(start, "01    /    光学研究施設   •   夜間区画", 44, 36, 23, Cyan);
        Label(start, "ECHO SHIFT", 40, 75, 78, Color.white, 515);
        Label(start, "分身と同時に床を踏み、緑の出口を目指す。", 44, 206, 22, Soft, 506);
        Block(start, new Color(.21f, .32f, .4f), Vector2.up, 44, -271, 470, 2);
        Label(start, "WASD  /  矢印", 44, 297, 24, Color.white);
        Label(start, "移動", 273, 297, 24, Soft);
        Label(start, "R", 44, 349, 24, Cyan);
        Label(start, "録画開始・終了", 273, 349, 24, Soft);
        Label(start, "1     /     E", 44, 401, 24, Cyan);
        Label(start, "再生  /  一時停止・再開", 273, 401, 22, Soft);
        Label(start, "Q", 44, 453, 24, Cyan);
        Label(start, "投影の ON・OFF", 273, 453, 24, Soft);
        var action = Block(start, Cyan, Vector2.up, 44, -545, 470, 70);
        Label(action.transform, "ENTER   /   START      ゲーム開始   ›", 0, 13, 25, Panel, 470).alignment = TextAnchor.MiddleCenter;

        game = Box(root, "HUD", middle, 0, 0, 0, 0);
        game.anchorMin = Vector2.zero;
        game.anchorMax = Vector2.one;
        var left = Block(game, Panel, Vector2.up, 26, -24, 385, 102);
        record = Label(left.transform, "", 22, 10, 24, Color.white);
        projection = Label(left.transform, "", 22, 52, 21, Cyan);
        var right = Block(game, Panel, Vector2.one, -26, -24, 320, 102);
        state = Label(right.transform, "", 22, 10, 24, Gold);
        Block(right.transform, new Color(.2f, .27f, .36f), Vector2.up, 22, -65, 276, 12);
        meter = Block(right.transform, Gold, Vector2.up, 22, -65, 0, 12);
        var bottom = Block(game, Panel, new Vector2(.5f, 0), 0, 20, 1020, 80);
        hint = Label(bottom.transform, "", 0, 3, 23, Color.white, 1020);
        hint.alignment = TextAnchor.MiddleCenter;
        Label(bottom.transform, "R   録画     1   再生     E   停止・再開     Q   投影切替     Backspace   やり直し     Esc   タイトル",
            0, 43, 18, Soft, 1020).alignment = TextAnchor.MiddleCenter;

        result = Block(root, Panel, middle, 0, 0, 690, 320).rectTransform;
        outcome = Label(result, "", 0, 22, 68, Cyan, 690);
        detail = Label(result, "", 0, 139, 26, Color.white, 690);
        outcome.alignment = detail.alignment = TextAnchor.MiddleCenter;
        Label(result, "ENTER   /   START    リトライ        ESC    タイトル", 0, 230, 22, Soft, 690)
            .alignment = TextAnchor.MiddleCenter;
        Refresh();
    }

    void LateUpdate() => Refresh();

    void Refresh()
    {
        bool clear = StageFlow.State == StageFlow.Phase.Clear;
        start.gameObject.SetActive(StageFlow.State == StageFlow.Phase.Title);
        result.gameObject.SetActive(clear || StageFlow.State == StageFlow.Phase.Caught);
        game.gameObject.SetActive(StageFlow.Playing);
        if (!StageFlow.Playing)
        {
            outcome.text = clear ? "CLEAR" : "GAME OVER";
            outcome.color = clear ? Cyan : new Color(1, .37f, .37f);
            detail.text = clear ? "光学研究施設から脱出した" :
                StageFlow.LostProjection ? "分身がドローンに捕まった" : "ドローンに捕まった";
            return;
        }
        record.text = holo.Recording ? $"●  録画中     {holo.Seconds:0.0} s" : $"録画停止     {holo.Seconds:0.0} s";
        record.color = holo.Recording ? new Color(1, .4f, .45f) : Color.white;
        string status = holo.Paused ? "一時停止" : "再生中";
        projection.text = holo.Playing ?
            $"投影   {(holo.IsVisible ? "ON" : "OFF")}    {status}   {holo.Elapsed:0.0} s" : "投影   OFF";
        state.text = enemy.State switch
        {
            EnemyController.Mode.Alert => "警戒中   /   ALERT",
            EnemyController.Mode.Chase => "追跡中   /   CHASE",
            EnemyController.Mode.Search => "捜索中   /   SEARCH",
            _ => "巡回中   /   PATROL"
        };
        state.color = meter.color = VisionField.ColorFor(enemy.State);
        meter.rectTransform.sizeDelta = new Vector2(276 * enemy.AlertFraction, 12);
        hint.text = Hint();
    }

    string Hint()
    {
        if (player.position.x > door.transform.position.x + 1)
            return "視界の扇を避けよう。壁の陰で巡回を待ち、緑の出口へ。";
        if (blue.IsPressed && amber.IsPressed) return "認証成功。扉を通って警備区画へ。";
        if (blue.IsPressed) return holo.Paused ? "分身を残して、本体でオレンジの床へ。" : "E で分身を青い床に留めよう。";
        if (holo.Recording) return "青い床の上で 2 秒待ち、R で録画を終えよう。";
        if (holo.Playing && !holo.IsVisible) return "Q で投影を ON にしよう。";
        if (holo.Paused) return "E で再開。分身が青い床に乗ったら、もう一度 E。";
        if (holo.Playing) return "分身が青い床に乗ったら E で一時停止。";
        return holo.Seconds > 0 ? "1 で再生し、青い床の上で E を押そう。R で録り直せる。" :
            "R で録画を開始し、青い床まで歩こう。";
    }

    void OnDestroy() => Destroy(font);
}
