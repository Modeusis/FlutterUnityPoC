using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.Core
{
    public class AndroidDebugger : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("Показывать кнопки для вызова методов из UnityEditorDebugger?")]
        public bool showDebugButtons = true;
        
        [Tooltip("Ссылка на UnityEditorDebugger. Если пусто, скрипт попытается найти его на этом же GameObject.")]
        public UnityEditorDebugger editorDebugger;

        [Header("Canvas UI References")]
        [Tooltip("Пустой объект (Panel или Image), внутри которого лежат кнопки. Удобно скрывать всё разом.")]
        public GameObject buttonsContainer;
        public Button sendWaypointButton;
        public Button simulateCoinButton;

        private float _deltaTime = 0.0f;
        private string _lastLogMessage = "No logs yet...";
        private LogType _lastLogType = LogType.Log;

        private void Start()
        {
            if (editorDebugger == null)
            {
                editorDebugger = GetComponent<UnityEditorDebugger>();
            }

            if (sendWaypointButton != null)
            {
                sendWaypointButton.onClick.AddListener(() =>
                {
                    if (editorDebugger != null) 
                        editorDebugger.SendMessage("SendNextWaypoint", SendMessageOptions.DontRequireReceiver);
                });
            }

            if (simulateCoinButton != null)
            {
                simulateCoinButton.onClick.AddListener(() =>
                {
                    if (editorDebugger != null) 
                        editorDebugger.SendMessage("SimulateCoinCollectionMessage", SendMessageOptions.DontRequireReceiver);
                });
            }

            UpdateButtonsVisibility();
        }

        private void OnEnable()
        {
            Application.logMessageReceived += HandleLog;
        }

        private void OnDisable()
        {
            Application.logMessageReceived -= HandleLog;
        }

        private void Update()
        {
            _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;
        }

        private void OnValidate()
        {
            UpdateButtonsVisibility();
        }

        private void UpdateButtonsVisibility()
        {
            if (buttonsContainer != null)
            {
                buttonsContainer.SetActive(showDebugButtons);
            }
            else
            {
                if (sendWaypointButton != null) sendWaypointButton.gameObject.SetActive(showDebugButtons);
                if (simulateCoinButton != null) simulateCoinButton.gameObject.SetActive(showDebugButtons);
            }
        }

        private void HandleLog(string logString, string stackTrace, LogType type)
        {
            _lastLogMessage = logString;
            _lastLogType = type;
        }

        private void OnGUI()
        {
            int w = Screen.width;
            int h = Screen.height;
            int fontSize = h * 3 / 100;
            
            GUIStyle textStyle = new GUIStyle(GUI.skin.label) { fontSize = fontSize };
            GUIStyle boxStyle = new GUIStyle(GUI.skin.box) { fontSize = fontSize };

            float padding = 20f;
            float currentY = padding;
            
            GUI.Box(new Rect(padding, padding, w - padding * 2, h * 0.2f), "Android Debugger", boxStyle);
            currentY += fontSize + padding;
            
            float msec = _deltaTime * 1000.0f;
            float fps = 1.0f / _deltaTime;
            string fpsText = string.Format("FPS: {0:0.} ({1:0.0} ms)", fps, msec);
            GUI.Label(new Rect(padding * 2, currentY, w - padding * 4, fontSize * 2), fpsText, textStyle);
            currentY += fontSize + padding;
            
            textStyle.normal.textColor = _lastLogType == LogType.Error || _lastLogType == LogType.Exception ? Color.red : 
                                         _lastLogType == LogType.Warning ? Color.yellow : Color.white;
            
            textStyle.wordWrap = true;
            GUI.Label(new Rect(padding * 2, currentY, w - padding * 4, fontSize * 5), $"Last Log:\n{_lastLogMessage}", textStyle);
            textStyle.normal.textColor = Color.white;
        }
    }
}