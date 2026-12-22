using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-120)]
public class HologramController : MonoBehaviour
{
    [SerializeField] Transform player;       // 本体
    [SerializeField] GameObject device;      // 機器(再生中は常に表示)
    [SerializeField] GameObject projection;  // 姿(ONのときだけ表示)

    const float Hz = 30f;   // 1秒に30回記録

    struct Sample { public Vector3 pos; public Quaternion rot; }

    List<Sample> saved = new List<Sample>();   // 保存した記録
    List<Sample> current = new List<Sample>(); // 記録中のデータ

    bool isRecording, isPlaying, isStopped, isOn = true;
    float timer;
    int index;

    InputAction recordAct, playAct, onOffAct, stopAct;
    public bool Recording => isRecording;
    public bool Playing => isPlaying;
    public bool Paused => isStopped && isPlaying;
    public float Seconds => (isRecording ? current.Count : saved.Count) / Hz;
    public float Elapsed => index / Hz;

    void OnDestroy()
    {
        recordAct?.Dispose();
        playAct?.Dispose();
        onOffAct?.Dispose();
        stopAct?.Dispose();
    }

    public bool IsVisible => isPlaying && isOn;   // 敵に見える状態か
    public Vector3 Position => transform.position;

    void Awake()
    {
        recordAct = MakeButton("Record", "<Keyboard>/r", "<Gamepad>/buttonWest");
        playAct = MakeButton("Play", "<Keyboard>/1", "<Gamepad>/buttonNorth");
        onOffAct = MakeButton("OnOff", "<Keyboard>/q", "<Gamepad>/buttonEast");
        stopAct = MakeButton("Stop", "<Keyboard>/e", "<Gamepad>/buttonSouth");
    }

    InputAction MakeButton(string name, string key, string pad)
    {
        var a = new InputAction(name, InputActionType.Button);
        a.AddBinding(key);
        a.AddBinding(pad);
        return a;
    }

    void OnEnable()
    {
        recordAct.Enable(); playAct.Enable(); onOffAct.Enable(); stopAct.Enable();
    }

    void OnDisable()
    {
        recordAct.Disable(); playAct.Disable(); onOffAct.Disable(); stopAct.Disable();
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        UpdateVisual();
    }

    void Update()
    {
        if (!StageFlow.Playing) return;
        if (recordAct.WasPressedThisFrame()) ToggleRecord();
        if (playAct.WasPressedThisFrame()) StartPlay();
        if (onOffAct.WasPressedThisFrame() && isPlaying) isOn = !isOn;           // 表示だけ切り替える
        if (stopAct.WasPressedThisFrame() && isPlaying) isStopped = !isStopped; // 動きを止める

        if (isRecording) Record();
        if (isPlaying && !isStopped) Play();

        UpdateVisual();
    }

    void ToggleRecord()
    {
        if (isRecording)
        {
            StageAudio.Play(Cue.Save);
            isRecording = false;
            if (current.Count >= 8) saved = current;   // 短すぎる記録は捨てる
            return;
        }
        if (isPlaying) return;   // 再生中は記録しない(仕様どおり)
        current = new List<Sample>();
        timer = 0f;
        StageAudio.Play(Cue.Record);
        isRecording = true;
    }

    void Record()
    {
        timer += Time.deltaTime;
        while (timer >= 1f / Hz)
        {
            timer -= 1f / Hz;
            current.Add(new Sample { pos = player.position, rot = player.rotation });
        }
    }

    void StartPlay()
    {
        if (isRecording || saved.Count < 2) return;
        StageAudio.Play(Cue.Replay);
        isPlaying = true;
        isStopped = false;
        isOn = true;
        index = 0;
        timer = 0f;
        Apply(0);   // 記録した開始地点から出る
    }

    void Play()
    {
        timer += Time.deltaTime;
        while (timer >= 1f / Hz)
        {
            timer -= 1f / Hz;
            index++;
            if (index >= saved.Count) { isPlaying = false; return; } // 最後まで進んだら消える
        }
        Apply(index);
    }

    void Apply(int i)
    {
        transform.SetPositionAndRotation(saved[i].pos, saved[i].rot);
    }

    void UpdateVisual()
    {
        device.SetActive(isPlaying);
        projection.SetActive(isPlaying && isOn);
    }

}
