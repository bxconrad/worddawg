using System;
using Unity.Netcode;

public class EventManager : NetworkBehaviour {
    public static EventManager Instance;

    //00 so it's not no break or anything anymore Well that's pretty great private NetworkManager nm;

    private void Awake() {
        print("1. EventManager Awake - Object exists in scene.");
        if (Instance == null) {
            Instance = this;
        }
        //So what do you mean it's OK     nm = NetworkManager.Singleton;
    }

    private void Start() {
        print(
            $"~EventManager Start - Is Host active? {NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening}");
    }

    public event EventHandler<EventArgs> OnGameStart;

    // Fired by dealer, listened by BetterRack
    public event EventHandler<RackContentsEventArgs> OnRackChanged;

    // Fired by UpdateBoardAbstract NewGame, OnUpdateWordEvent, ReplaceRackAfterEvent; listener is Dealer
    public event EventHandler<RackContentsEventArgs> OnDeal;
    public event EventHandler<SubmitWordEventArgs> OnSubmitWord;
    public event EventHandler<EventArgs> OnGameEnd;
    public event EventHandler<EventArgs> OnRepeatGame;
    public event EventHandler<EventArgs> OnReplaceRack;
    public event EventHandler<EventArgs> OnGameManagerInitialize;
    public event EventHandler<StartSetupEventArgs> OnNotifyClientStarted;
    public event EventHandler<StartSetupEventArgs> OnNotifyHostStarted;


    public override void OnNetworkSpawn() {
        print(
            $"EventManager.OnNetworkSpawn clientId {NetworkManager.Singleton.LocalClientId}  Host? {NetworkManager.Singleton.IsHost}  Client? {NetworkManager.Singleton.IsClient} IsSpawned {IsSpawned} ");
        // Only spawn on the server/host side
        if (IsServer && !IsSpawned) {
            print("EventManager.OnNetworkSpawn call NetworkObject.Spawn() ");
            NetworkObject.Spawn();
        }
    }


    [Rpc(SendTo.Server)]
    public void TriggerOnClientStartedRpc(string userName) {
        print($"~*** EventManager.TriggerOnClientStartedRpc {userName}");
        OnNotifyClientStarted?.Invoke(this, new StartSetupEventArgs {
            localClientId = NetworkManager.Singleton.LocalClientId,
            userName = userName
        });
    }

    [Rpc(SendTo.NotServer)]
    public void TriggerOnHostStartedRpc(string userName) {
        print($"~*~~~EventManager.TriggerOnHostStartedRpc {userName}");
        OnNotifyHostStarted?.Invoke(this, new StartSetupEventArgs {
            localClientId = NetworkManager.Singleton.LocalClientId,
            userName = userName
        });
    }

    // called from gameManager.RepeatGame. bcdo test
    public void TriggerOnRepeatGame() {
        print("~EventManager.TriggerOnRepeatGame");
        if (IsHosted()) {
            TriggerOnRepeatGameRpc();
        }
        else {
            TriggerOnRepeatGameLocal();
        }
    }


    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnRepeatGameRpc() {
        print("~EventManager.TriggerOnRepeatGameRpc ");
        TriggerOnRepeatGameLocal();
    }

    private void TriggerOnRepeatGameLocal() {
        print("~EventManager.TriggerOnRepeatGameLocal");
        OnRepeatGame?.Invoke(this, EventArgs.Empty);
    }

    // ends game and shows stats
    public void TriggerOnGameEnd() {
        print("~EventManager.TriggerOnGameEnd");
        if (IsHosted()) {
            TriggerOnGameEndRpc();
        }
        else {
            TriggerOnGameEndLocal();
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnGameEndRpc() {
        print("~EventManager.TriggerOnGameEndRpc ");
        TriggerOnGameEndLocal();
    }

    private void TriggerOnGameEndLocal() {
        print("~EventManager.TriggerOnGameEndLocal");
        OnGameEnd?.Invoke(this, EventArgs.Empty);
    }

    // Called from GameManager.NewHostedGame
    // only called on the host
    public void TriggerOnGameStart(string userName) {
        print($"~EventManager.TriggerOnGameStart IsServer {IsServer} ");
        if (IsServer) {
            TriggerOnGameStartRpc(userName);
        }
        else if (IsNotHosted()) {
            TriggerOnGameStartLocal(userName);
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnGameStartRpc(string userName) {
        print($"~*~EventManager.TriggerOnGameStartRpc  IsServer {IsServer} ");
        TriggerOnGameStartLocal(userName);
    }

    private void TriggerOnGameStartLocal(string userName) {
        print("~*~EventManager.TriggerOnGameStartLocal");
        OnGameStart?.Invoke(this, EventArgs.Empty);
    }

    public void TriggerOnRackChanged(string rackLetters, bool isNearEndGame) {
        print($"~EventManager.TriggerOnRackChanged IsServer? {IsServer}");

        if (IsServer) {
            TriggerOnRackChangedRpc(rackLetters, isNearEndGame);
        }
        else if (IsNotHosted()) {
            TriggerOnRackChangedLocal(rackLetters, isNearEndGame);
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnRackChangedRpc(string rackLetters, bool isNearEndGame) {
        print("~EventManager.TriggerOnRackChangedRpc");
        TriggerOnRackChangedLocal(rackLetters, isNearEndGame);
    }

    private void TriggerOnRackChangedLocal(string rackLetters, bool isNearEndGame) {
        print("~EventManager.TriggerOnRackChangedLocal");
        OnRackChanged?.Invoke(this, new RackContentsEventArgs {
            rackLetters = rackLetters,
            isNearEnd = isNearEndGame
        });
    }

    public void TriggerOnReplaceRack() {
        print("~EventManager.TriggerOnReplaceRack");

        if (IsHosted()) {
            TriggerOnReplaceRackRpc();
        }
        else {
            TriggerOnReplaceRackLocal();
        }
    }


    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnReplaceRackRpc() {
        print("~EventManager.TriggerOnReplaceRack");
        TriggerOnReplaceRackLocal();
    }

    private void TriggerOnReplaceRackLocal() {
        print("~EventManager.TriggerOnReplaceRackLocal");
        OnReplaceRack?.Invoke(this, EventArgs.Empty);
    }

    // only trigger deal if we are not client (host or not playing a hosted game)
    // called from UpdateBoard.NewGame and OnUpdateWordEvent 
    // also from dealer via replaceRack
    public void TriggerOnDeal(string rackLetters) {
        print($"~~EventManager.TriggerOnDeal  isAuthoritative? {IsAuthoritative()} ");

        if (IsAuthoritative()) {
            TriggerOnDealLocal(rackLetters);
        }
    }


    private void TriggerOnDealLocal(string rackLetters) {
        print("~EventManager.TriggerOnDealLocal");
        OnDeal?.Invoke(this, new RackContentsEventArgs {
            rackLetters = rackLetters.Trim()
        });
    }


    public void TriggerOnSubmitWord(string newWordString, string originalWordString, long wordId, string rackWord) {
        print("~EventManager.TriggerOnSubmitWord ");
        if (IsHosted()) {
            TriggerOnSubmitWordRpc(newWordString, originalWordString, wordId, rackWord);
        }
        else {
            TriggerOnSubmitWordLocal(newWordString, originalWordString, wordId, rackWord);
        }
    }

    private void TriggerOnSubmitWordLocal(string newWordString, string originalWordString, long wordId,
        string rackWord) {
        print($"~EventManager.TriggerOnSubmitWordLocal word {newWordString}");
        //   EventManager.Instance.OnRackChanged?.Invoke(this, new EventManager.RackContentsEventArgs {
        OnSubmitWord?.Invoke(this, new SubmitWordEventArgs {
            contents = newWordString,
            previousContents = originalWordString,
            wordId = wordId,
            rackWord = rackWord
        });
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnSubmitWordRpc(string newWordString, string originalWordString, long wordId,
        string rackWord) {
        print($"~EventManager.TriggerOnSubmitWordRpc word {newWordString}");
        TriggerOnSubmitWordLocal(newWordString, originalWordString, wordId, rackWord);
    }

    //---------------------------
    public void TriggerOnGameManagerInitialize() {
        print("~EventManager.TriggerOnGameManagerInitialize ");
        if (IsHosted()) {
            TriggerOnGameManagerInitializeRpc();
        }
        else {
            TriggerOnGameManagerInitializeLocal();
        }
    }

    private void TriggerOnGameManagerInitializeLocal() {
        print("~EventManager.TriggerOnGameManagerInitializeLocal");
        //   EventManager.Instance.OnRackChanged?.Invoke(this, new EventManager.RackContentsEventArgs {
        OnGameManagerInitialize?.Invoke(this, EventArgs.Empty);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnGameManagerInitializeRpc() {
        print("~EventManager.TriggerOnGameManagerInitializeRpc");
        TriggerOnGameManagerInitializeLocal();
    }


    //-----------------------------------------------------
    private static bool IsHosted() {
        var retVal = NetworkManager.Singleton.IsListening;
        print($"~EventManager.IsHosted retVal {retVal}  ");
        return retVal;
    }

    private static bool IsNotHosted() {
        return !IsHosted();
    }

    // We are either the server in a hosted game or the game is not hosted
    private bool IsAuthoritative() {
        var retVal = !NetworkManager.Singleton.IsListening || NetworkManager.Singleton.IsServer;
        print($"~EventManager.isAuthoritative retVal {retVal}  ");
        return retVal;
    }

    private void ShowListeners(Delegate _myEventHandler) {
        if (_myEventHandler == null) {
            print("~EventManager.ShowListeners No subscribers.");
            return;
        }

        foreach (var delegado in _myEventHandler.GetInvocationList()) {
            print($"~EventManager.ShowListeners Subscriber: {delegado.Method.Name} on {delegado.Target}");
        }
    }

    public class RackContentsEventArgs : EventArgs {
        public bool isNearEnd;
        public string rackLetters;
    }

    // public class GameStartEventArgs : EventArgs {
    //     public string userName;
    // }

    public class StartSetupEventArgs : EventArgs {
        public ulong localClientId;
        public string userName;
    }


    public class SubmitWordEventArgs : EventArgs {
        public string contents;
        public string previousContents;
        public string rackWord;
        public long wordId;
    }

    public class IntEventArgs : EventArgs {
        public int theInt;
    }
}