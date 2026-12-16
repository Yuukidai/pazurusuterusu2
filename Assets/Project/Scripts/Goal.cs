using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float radius = 1.2f;

    bool cleared;
    float timer;
    GUIStyle style;

    void Update()
    {
        if (!cleared)
        {
            Vector3 d = player.position - transform.position;
            d.y = 0;
            if (d.magnitude < radius) cleared = true;
            return;
        }
        timer += Time.deltaTime;
        if (timer > 3f) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnGUI()
    {
        if (!cleared) return;
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.box);
            style.fontSize = 56;
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = Color.white;
        }
        GUI.Box(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 60, 500, 120), "CLEAR!", style);
    }
}