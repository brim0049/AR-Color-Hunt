using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARPlacementManager : MonoBehaviour
{
    [SerializeField] private GameObject playAreaPrefab;

    private ARRaycastManager raycastManager;
    private GameObject spawnedPlayArea;
    private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
        if (raycastManager == null)
        {
            Debug.LogError("ARPlacementManager : ARRaycastManager manquant sur XR Origin !");
        }
    }

    void Update()
    {
        if (raycastManager == null)
            return;

        // Sur téléphone : ancien Input System
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began)
            return;

        Vector2 screenPos = touch.position;

        if (raycastManager.Raycast(screenPos, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            if (spawnedPlayArea == null)
            {
                spawnedPlayArea = Instantiate(playAreaPrefab, hitPose.position, hitPose.rotation);
                Debug.Log("PlayArea instanciée à " + hitPose.position);
            }
            else
            {
                spawnedPlayArea.transform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
                Debug.Log("PlayArea déplacée à " + hitPose.position);
            }

            if (GameManager.Instance != null)
            {
                Debug.Log("ARPlacementManager : OnPlayAreaPlaced");
                GameManager.Instance.OnPlayAreaPlaced(spawnedPlayArea.transform);
            }
        }
        else
        {
            // Normal hors du plane
        }
    }
}
