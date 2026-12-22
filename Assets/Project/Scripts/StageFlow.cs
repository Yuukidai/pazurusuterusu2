using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-200)]
public class StageFlow : MonoBehaviour
{
    public enum Phase { Title, Playing, Clear, Caught, Reloading }
    public static Phase State { get; private set; }
    public static bool Playing => State == Phase.Playing;
    public static bool LostProjection { get; private set; }

    static bool retry;
    static bool caught, reachedGoal;

    void Awake()
    {
        State = retry ? Phase.Playing : Phase.Title;
        retry = caught = reachedGoal = LostProjection = false;
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        var pad = Gamepad.current;
        bool confirm = keyboard?.enterKey.wasPressedThisFrame == true ||
                       pad?.startButton.wasPressedThisFrame == true;
        if (State == Phase.Title)
        {
            if (confirm) State = Phase.Playing;
            return;
        }
        if (State == Phase.Reloading) return;
        bool title = keyboard?.escapeKey.wasPressedThisFrame == true ||
                     pad?.selectButton.wasPressedThisFrame == true;
        if (title || (confirm && !Playing) || keyboard?.backspaceKey.wasPressedThisFrame == true)
        {
            retry = !title;
            State = Phase.Reloading;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public static void ReachGoal() => reachedGoal = true;

    public static void Capture(bool projection)
    {
        caught = true;
        LostProjection = projection;
    }

    // All gameplay checks run in Update. Resolve simultaneous results once.
    void LateUpdate()
    {
        if (!Playing || (!caught && !reachedGoal)) return;
        State = caught ? Phase.Caught : Phase.Clear;
        StageAudio.Play(caught ? Cue.Failure : Cue.Clear);
    }
}
