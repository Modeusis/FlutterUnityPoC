using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Project.Scripts.Core
{
    public class UnityEditorDebugger : MonoBehaviour
    {
        public PlayerController playerController;

        private readonly float[,] _gpsWaypoints = {
            {52.22970f, 21.01220f},
            {52.22990f, 21.01200f},
            {52.22990f, 21.01240f},
            {52.22950f, 21.01240f},
            {52.22950f, 21.01200f},
            {52.22970f, 21.01200f}
        };

        private int _currentWaypointIndex = 0;

        private InputAction _sendWaypointAction;
        private InputAction _simulateCoinAction;

        private void Awake()
        {
            _sendWaypointAction = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/space");
            _simulateCoinAction = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/c");

            _sendWaypointAction.performed += _ => SendNextWaypoint();
            _simulateCoinAction.performed += _ => SimulateCoinCollectionMessage();
        }

        private void OnEnable()
        {
            _sendWaypointAction.Enable();
            _simulateCoinAction.Enable();
        }

        private void OnDisable()
        {
            _sendWaypointAction.Disable();
            _simulateCoinAction.Disable();
        }

        private void OnDestroy()
        {
            _sendWaypointAction.performed -= _ => SendNextWaypoint();
            _simulateCoinAction.performed -= _ => SimulateCoinCollectionMessage();
            
            _sendWaypointAction.Dispose();
            _simulateCoinAction.Dispose();
        }

        private void SendNextWaypoint()
        {
            if (playerController == null) return;

            float lat = _gpsWaypoints[_currentWaypointIndex, 0];
            float lng = _gpsWaypoints[_currentWaypointIndex, 1];

            string payload = string.Format(CultureInfo.InvariantCulture, "{0},{1}", lat, lng);
        
            Debug.Log($"[Debugger] Sending GPS to PlayerController: {payload}");
            playerController.UpdateGPS(payload);

            _currentWaypointIndex = (_currentWaypointIndex + 1) % _gpsWaypoints.GetLength(0);
        }

        private void SimulateCoinCollectionMessage()
        {
            Debug.Log("[Debugger] Emulating SendToFlutter.Send(\"CoinCollected\")");
            SendToFlutter.Send("CoinCollected");
        }
    }
}