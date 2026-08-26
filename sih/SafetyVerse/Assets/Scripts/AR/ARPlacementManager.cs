using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace SafetyVerse.AR
{
    /// <summary>
    /// Handles detecting planes and placing the Mine Environment prefab in AR.
    /// </summary>
    [RequireComponent(typeof(ARRaycastManager))]
    public class ARPlacementManager : MonoBehaviour
    {
        public GameObject mineEnvironmentPrefab;
        private GameObject spawnedEnvironment;
        
        private ARRaycastManager raycastManager;
        private ARPlaneManager planeManager;
        private List<ARRaycastHit> hits = new List<ARRaycastHit>();

        public bool isPlaced { get; private set; } = false;

        void Awake()
        {
            raycastManager = GetComponent<ARRaycastManager>();
            planeManager = GetComponent<ARPlaneManager>();
        }

        void Update()
        {
            if (isPlaced) return;

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
                    {
                        Pose hitPose = hits[0].pose;
                        
                        spawnedEnvironment = Instantiate(mineEnvironmentPrefab, hitPose.position, hitPose.rotation);
                        isPlaced = true;

                        // Optionally, disable plane detection after placement to save performance
                        if (planeManager != null)
                        {
                            planeManager.enabled = false;
                        }

                        // Notify listeners that environment is placed
                        SendMessage("OnEnvironmentPlaced", SendMessageOptions.DontRequireReceiver);
                    }
                }
            }
        }
    }
}
