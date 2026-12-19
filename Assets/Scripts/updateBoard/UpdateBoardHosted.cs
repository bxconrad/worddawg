using Unity.Netcode;
using Random = UnityEngine.Random;

public class UpdateBoardHosted : UpdateBoardTwo {
    protected void Start() {
        print("~UpdateBoardHosted.Start");
        // if (NetworkManager.Singleton.IsClient) {
        //     TriggerClientStarted();
        // }
    }

    protected override void OnEnable() {
        base.OnEnable();
        print($"~UpdateBoardHosted.OnEnable  {GetType()}");
        EventManager.Instance.OnNotifyClientStarted += OnNotifyClientStartedEvent;
        EventManager.Instance.OnNotifyHostStarted += OnNotifyHostStartedEvent;
    }

    protected override void OnDisable() {
        base.OnDisable();
        print($"UpdateBoardHosted.OnDisable {GetType()}");
        EventManager.Instance.OnNotifyClientStarted -= OnNotifyClientStartedEvent;
        EventManager.Instance.OnNotifyHostStarted -= OnNotifyHostStartedEvent;
    }

    // called from Start() on Client
    // triggers event ClientStarted on host to tell host client has started
    private void TriggerClientStarted() {
        if (EventManager.Instance.IsServer) return;
        // when client is ready, notify the server 
        var userName = ServiceLocator.instance.gameParameters.userName + "-CLIENT";
        print($"~*~UpdateBoardHosted.TriggerClientStarted call TriggerOnClientStartedRpc {userName}");
        EventManager.Instance.TriggerOnClientStartedRpc(userName);
    }

    // override NewGame for client to call TriggerClientStarted
    // Host starts first and will wait to get this message.
    // Both call base.NewGame when client and server are started
    public override void NewGame() {
        print("~*~UpdateBoardHosted.NewGame do nothing \n");
        InitializeVariables();
        if (NetworkManager.Singleton.IsClient) {
            TriggerClientStarted();
        }
    }

    // this event will be triggered on the client after the host receives the client started notification
    private void OnNotifyHostStartedEvent(object sender, EventManager.StartSetupEventArgs eventArgs) {
        print($"~*~~UpdateBoardHosted.OnNotifyHostStartedEvent {eventArgs.userName} ");
        opponentName = eventArgs.userName;
        CanvasGroupHandler.instance.FadeIn(serviceLocator.updateBoardCanvasGroup);
        base.NewGame();
    }

    // host starts first and does nothing. Waits for client to start
    // client Start() triggers OnNotifyClientStartedEvent from NewGame
    //  - OnNotifyClientStartedEvent will run on host to notify that client is ready
    // - Host invokes OnNotifyHostStartedEvent back to the client
    // - then start game on host
    // - client  starts game after receiving HostStarted Event
    private void OnNotifyClientStartedEvent(object sender, EventManager.StartSetupEventArgs eventArgs) {
        print(
            $"~*~~UpdateBoardHosted.OnNotifyClientStartedEvent {eventArgs.userName} isHost {EventManager.Instance.IsHost} ");
        opponentName = eventArgs.userName;
        // notify back to the client to start after the host has started
        // if (EventManager.Instance.IsHost) {
        EventManager.Instance.TriggerOnHostStartedRpc(gameParameters.userName + "-HOST");
        //  }
        print("~UpdateBoardHosted.OnNotifyClientStartedEvent call base.NewGame ");
        CanvasGroupHandler.instance.FadeIn(serviceLocator.updateBoardCanvasGroup);
        base.NewGame();
    }

    protected override void GetPlayerOrder() {
        print("~ *** UpdateBoardHosted.GetPlayerOrder ");

        Player player1 = null;
        Player player2 = null;
        // We want the local player to have their grid on the left
        // but this is confusing as player1/2 will be opposite on client/host bcdo fix
        if (NetworkManager.Singleton.IsServer) {
            player1 = new Player(gameParameters.userName, wordGrid1, scoreGrid1, 1) {
                isLocal = true
            };
            player2 = new Player(GetOpponentName(), wordGrid2, scoreGrid2, 2) {
                isLocal = false
            };
        }
        else {
            player1 = new Player(GetOpponentName(), wordGrid2, scoreGrid2, 1) {
                isLocal = false
            };
            player2 = new Player(gameParameters.userName, wordGrid1, scoreGrid1, 2) {
                isLocal = true
            };
        }
        var r = Random.Range(0, 2);
        r = 0;
        print($"~UpdateBoardHosted.GetPlayerOrder r {r}\n");
        if (r == 0) {
            //bcdo synch with server
            players = new[] { player1, player2 };
        }
        else {
            players = new[] { player2, player1 };
        }
    }
}