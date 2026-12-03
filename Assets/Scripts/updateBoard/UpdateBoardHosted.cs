using Unity.Netcode;
using Random = UnityEngine.Random;

public class UpdateBoardHosted : UpdateBoardTwo {
    private bool isRepeat;

    protected void Start() {
        print("~UpdateBoardHosted.Start");
        // initializeVariables no longer runs in base.start, it gets called on NewGame()
        // but since hosted doesn't call NewGame to start we call it here.. for now
        isRepeat = true;
        InitializeVariables();

        TriggerClientStarted();
    }

    protected override void OnEnable() {
        base.OnEnable();
        print($"UpdateBoardHosted.OnEnable  {GetType()}");
        EventManager.Instance.OnNotifyClientStarted += OnNotifyClientStartedEvent;
        EventManager.Instance.OnNotifyHostStarted += OnNotifyHostStartedEvent;
    }

    protected override void OnDisable() {
        base.OnDisable();
        print($"UpdateBoardHosted.OnDisable {GetType()}");
        EventManager.Instance.OnNotifyClientStarted -= OnNotifyClientStartedEvent;
        EventManager.Instance.OnNotifyHostStarted -= OnNotifyHostStartedEvent;
    }

    private void TriggerClientStarted() {
        if (EventManager.Instance.IsServer) return;
        // when client is ready, notify the server 
        var userName = gameParameters.userName + "-CLIENT";
        print($"UpdateBoardHosted.Start call TriggerOnClientStartedRpc {userName}");
        EventManager.Instance.TriggerOnClientStartedRpc(userName);
    }

    // override NewGame so it doesn't do anything. We will call base.NewGame when client and server are started
    public override void NewGame() {
        print("~UpdateBoardHosted.NewGame do nothing  \n");
        // if (isRepeat) {
        //     //bcdo not good . depends on NewGame running b4 start
        //     Start();
        // }
    }

    // this event will be triggered on the client after the host receives the client started notification
    private void OnNotifyHostStartedEvent(object sender, EventManager.StartSetupEventArgs eventArgs) {
        print($"~ *** UpdateBoardHosted.OnStartSetupEvent {eventArgs.userName} ");
        opponentName = eventArgs.userName;
        base.NewGame();
    }

    // this event will be sent to the host from client Start() and triggered on the host to notify that client is ready
    // it will start the game on the server, then notify back to the client to start the game on their end
    private void OnNotifyClientStartedEvent(object sender, EventManager.StartSetupEventArgs eventArgs) {
        print($"~ *** UpdateBoardHosted.OnStartSetupEvent {eventArgs.userName} ");
        opponentName = eventArgs.userName;
        base.NewGame();
        // notify back to the client to start after the host has started
        if (EventManager.Instance.IsHost) {
            EventManager.Instance.TriggerOnHostStartedRpc(gameParameters.userName + "-HOST");
        }
    }


    protected override void GetPlayerOrder() {
        print("~ *** UpdateBoardHosted.GetPlayerOrder ");

        Player player1 = null;
        Player player2 = null;
        // We want the local player to have their grid on the left
        // but this is confusing as player1/2 will be opposite on client/host bcdo fix
        if (NetworkManager.Singleton.IsServer) {
            player1 = new Player(gameParameters.userName, wordGrid1, scoreGrid1);
            player2 = new Player(GetOpponentName(), wordGrid2, scoreGrid2);
        }
        else {
            player1 = new Player(GetOpponentName(), wordGrid2, scoreGrid2);
            player2 = new Player(gameParameters.userName, wordGrid1, scoreGrid1);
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