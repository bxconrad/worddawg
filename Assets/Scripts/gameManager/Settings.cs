using TMPro;
using UnityEngine;
using Toggle = UnityEngine.UI.Toggle;

public class Settings : MonoBehaviour {
    //  [SerializeField] private TMP_Dropdown botLevelDropdown;
    [SerializeField] private Toggle soundToggle;

    //  [SerializeField] private Toggle twoPlayerToggle;
    [SerializeField] private GameParameters gameParameters;

    [SerializeField] public TMP_InputField userNameText;
    //  [SerializeField] private Toggle humanPlayerToggle;

    private void Start() {
        soundToggle.onValueChanged.AddListener(delegate { SoundToggleValueChanged(soundToggle); });
        soundToggle.isOn = GetIsSound();
        userNameText.onValueChanged.AddListener(delegate { UserNameInputFieldValueChanged(userNameText); });
        userNameText.text = GetUserName();
        print("~Settings.Start end " + PlayerPrefs.GetInt(MyPrefs.PREFS_RT_BOT_LEVEL) + "\n");
    }

    private void OnEnable() {
        print("~Settings.OnEnable  \n");
        Start();
    }

    private void SoundToggleValueChanged(Toggle toggle) {
        var val = toggle.isOn;
        PlayerPrefs.SetString(MyPrefs.PREFS_RT_IS_SOUND, val.ToString());
        print("~Settings.SoundToggleValueChanged " + val + " \n");
    }

    private void UserNameInputFieldValueChanged(TMP_InputField val) {
        PlayerPrefs.SetString(MyPrefs.PREFS_RT_USER_NAME, val.text);
        //print("~Settings.UserNameInputFieldValueChanged " + val + " \n");
    }

    public static string GetUserName() {
        var userName = PlayerPrefs.GetString(MyPrefs.PREFS_RT_USER_NAME, MyPrefs.DEFAULT_USER_NAME);
        // print("~Settings.GetUserName " + userName + " \n");
        return userName;
    }

    public static bool GetIsSound() {
        var retVal = PlayerPrefs.GetString(MyPrefs.PREFS_RT_IS_SOUND, MyPrefs.DEFAULT_IS_SOUND).ToUpper()
            .Equals("TRUE");
        // print("~Settings.GetIsSound " + retVal + " \n");
        return retVal;
    }
}