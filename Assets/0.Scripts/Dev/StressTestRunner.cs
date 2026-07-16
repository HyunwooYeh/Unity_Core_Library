using System;
using System.Text;
using UnityEngine;

// 성능 측정용 부하 발생기. 오버레이 문자열은 1초 간격으로만 갱신하지만
// GC 캡처 시에는 showOverlay를 꺼서 측정 오염을 제거할 것.
public class StressTestRunner : MonoBehaviour
{
    [SerializeField] private int targetCount = 200;
    [SerializeField] private float spawnPerSecond = 20f;
    [SerializeField] private bool autoStart = true;
    [SerializeField] private bool showOverlay = true;

    private readonly StringBuilder _sb = new(128);
    private string _overlay = "";
    private float _spawnBuffer;
    private float _deltaAvg;
    private float _nextOverlayAt;
    private int _gcBase;
    private bool _running;

    private void Start()
    {
        _running = autoStart;
        _gcBase = GC.CollectionCount(0);
    }

    public void Toggle() => _running = !_running;

    private void Update()
    {
        _deltaAvg = Mathf.Lerp(_deltaAvg <= 0f ? Time.unscaledDeltaTime : _deltaAvg, Time.unscaledDeltaTime, 0.03f);

        if (_running && MonsterSpawner.instance)
        {
            _spawnBuffer += spawnPerSecond * Time.unscaledDeltaTime;
            while (_spawnBuffer >= 1f)
            {
                _spawnBuffer -= 1f;
                if (MonsterSpawner.instance.ActiveCount >= targetCount) break;
                MonsterSpawner.instance.Spawn();
            }
        }

        if (showOverlay && Time.unscaledTime >= _nextOverlayAt)
        {
            _nextOverlayAt = Time.unscaledTime + 1f;
            _sb.Clear();
            _sb.Append("FPS ").Append((1f / Mathf.Max(_deltaAvg, 0.0001f)).ToString("F1"));
            _sb.Append("  Active ").Append(MonsterSpawner.instance ? MonsterSpawner.instance.ActiveCount : 0);
            _sb.Append("  GC(Gen0) ").Append(GC.CollectionCount(0) - _gcBase);
            _sb.Append("  Heap ").Append((GC.GetTotalMemory(false) / (1024 * 1024f)).ToString("F1")).Append("MB");
            _overlay = _sb.ToString();
        }
    }

    private void OnGUI()
    {
        if (!showOverlay) return;
        GUI.Label(new Rect(10, 10, 600, 24), _overlay);
    }
}
