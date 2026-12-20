using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;
using Photon.Realtime;

public class LobbyManager : MonoBehaviourPunCallbacks
{
    [SerializeField] private TMP_InputField OyuncuAdiInput; 

    private void Awake()
    {
       
        PhotonNetwork.AutomaticallySyncScene = true;

       
        PhotonNetwork.ConnectUsingSettings();

        if (PlayerPrefs.HasKey("OyuncuAdi"))
        {
            OyuncuAdiInput.text = PlayerPrefs.GetString("OyuncuAdi");
        }
        if (!PlayerPrefs.HasKey("SesTercihi"))
        {
            PlayerPrefs.SetInt("SesTercihi",1);
        }
       
    }
    public void OdaKurVeyaBaglan()
    {
        string OyuncuAdi = OyuncuAdiInput.text.Trim(); 
        PlayerPrefs.SetString("OyuncuAdi", OyuncuAdi);
       
        if (string.IsNullOrEmpty(OyuncuAdi))
        {
            Debug.LogWarning("Nickname bos olamaz!");
            
        }

        PhotonNetwork.NickName = OyuncuAdi;

        if (PhotonNetwork.IsConnectedAndReady)
        {
            JoinOrCreateRoom();
        }
        else
        {
            Debug.LogWarning("Photon henuz baglanmadi!");
            PhotonNetwork.ConnectUsingSettings(); 
        }
    }   
    private void JoinOrCreateRoom()
    {
        string roomName = "Room1"; 
      
        RoomOptions options = new()
        {          
            MaxPlayers = 2
        };

       
        PhotonNetwork.JoinOrCreateRoom(roomName, options, TypedLobby.Default);
    }
    public override void OnJoinedRoom()
    { 
       
        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.LoadLevel("OyunSahnesi"); 
        }
    }

}
