using UnityEngine;

public class SessionTester : MonoBehaviour {
    [SerializeField] private WordDawgSessionManager sessionManager;

    //[Header("Testing Join Code")] [SerializeField]
    //private string codeToJoin = ""; // Type the host's code here in the Inspector to test joining

    private async void Update() {
        // Press 'H' to host a session
        if (Input.GetKeyDown(KeyCode.H)) {
            Debug.Log("~SessionTester.Update Test: Attempting to host session...");
            var joinCode = await sessionManager.CreateSessionAsync("Test Room");

            if (!string.IsNullOrEmpty(joinCode)) {
                Debug.Log(
                    $"~SessionTester.Update  SUCCESS! Hosted session. Copy this Join Code to your other player: {joinCode}");
            }
        }

        // Press 'J' to join a session using the code typed in the Inspector
        if (Input.GetKeyDown(KeyCode.J)) {
            // if (string.IsNullOrEmpty(codeToJoin)) {
            //     Debug.LogWarning(
            //         "~SessionTester.Update Please enter a join code in the 'Code To Join' field in the Inspector first!");
            //     return;
            // }

            Debug.Log(
                $"~SessionTester.Update : Attempting to join session with name: {WordDawgSessionManager.SESSION_NAME}...");
            var success = await sessionManager.JoinSessionByNameAsync(WordDawgSessionManager.SESSION_NAME);

            if (success) {
                Debug.Log("~SessionTester.Update Test SUCCESS! Joined the session. ");
            }
            else {
                Debug.LogError("~SessionTester.Update  FAILED to join session.");
            }
        }
    }
}
/*
How to use it to test right now:
Put WordDawgSessionManager and SessionTester on the same GameObject (or drag your manager into the Session Manager slot on the tester).

Hit Play in Unity.

Check your Console. It will automatically initialize UGS and sign in anonymously.

Press H on your keyboard to create a session. Look at the Unity Console for the generated join code (e.g., AB12CD).

(If testing with two separate builds/editors) Type that code into the Code To Join field in the second instance, and press J to join!

*/