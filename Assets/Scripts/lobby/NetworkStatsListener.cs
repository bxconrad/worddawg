using Unity.Netcode;
using UnityEngine;

public class NetworkStatsListener : MonoBehaviour {
    private void OnEnable() {
        if (NetworkManager.Singleton != null) {
            NetworkManager.Singleton.OnServerStarted += OnServerStarted;
        }
    }

    private void OnDisable() {
        if (NetworkManager.Singleton != null) {
            NetworkManager.Singleton.OnServerStarted -= OnServerStarted;
        }
    }

    private void OnServerStarted() {
        if (NetworkManager.Singleton.IsHost) {
            Debug.Log("NetworkStatsListener.OnServerStarted Host has successfully started!");
        }
    }
}