using System.Globalization;
using UnityEngine;

namespace _Project.Scripts.Core
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float movementSpeed = 5f;
    
        private Vector3 targetPosition;
        private bool isMoving = false;
        private float timeSinceLastGps = 0f;
        
        private const float BaseLat = 52.2297f;
        private const float BaseLng = 21.0122f;
        
        private const float CoordinateScale = 10000f; 

        void Start()
        {
            targetPosition = transform.position;
            
            Application.targetFrameRate = 60;
            
            SendToFlutter.Send("scene_loaded");
        }

        void Update()
        {
            if (isMoving)
            {
                timeSinceLastGps += Time.deltaTime;
                
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, movementSpeed * Time.deltaTime);
                
                if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
                {
                    isMoving = false;
                    Debug.Log($"[PoC] Target reached. Perceived latency + travel time: {timeSinceLastGps:F2}s");
                }
            }
        }
    
        public void UpdateGPS(string gpsData)
        {
            Debug.Log($"[PoC] Received GPS Data from Flutter: {gpsData}");
        
            string[] coords = gpsData.Split(',');
            if (coords.Length == 2)
            {
                if (float.TryParse(coords[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float lat) &&
                    float.TryParse(coords[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float lng))
                {
                    float xOffset = (lng - BaseLng) * CoordinateScale;
                    float zOffset = (lat - BaseLat) * CoordinateScale;

                    targetPosition = new Vector3(xOffset, transform.position.y, zOffset);
                    isMoving = true;
                    timeSinceLastGps = 0f;
                }
                else
                {
                    Debug.LogError("[PoC] Failed to parse incoming GPS coordinates.");
                }
            }
        }
    }
}