using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviourPunCallbacks
{
    public static GameManager Instance;

    [Header("Player ve UI Atamalari")]
    public GameObject OyuncuPrefab;
    public TMP_Text GeriSayimSayaciText;
    public GameObject BekleniyorYazisiText;

    private bool OyunBasladiMi = false;

    [Header("Paneller")]
    public GameObject KazandinPanel;

    [Header("Ses İslemleri")]

    [SerializeField] AudioSource SesKaynagi;
    [SerializeField] GameObject AyarPaneli;
    [SerializeField] Toggle SesToggle;

    bool sagHavuzTamam;
    bool solHavuzTamam;

    [SerializeField] GameObject OrtakKapi;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        StartCoroutine(OyuncuOlustur());
        BekleniyorYazisiText.SetActive(true);
        GeriSayimSayaciText.gameObject.SetActive(false);

        bool SesAcikMi = PlayerPrefs.GetInt("SesTercihi") != 0;
        SesKaynagi.mute = !SesAcikMi;
        SesToggle.isOn = SesAcikMi;
    }

    IEnumerator OyuncuOlustur()
    {

        while (!PhotonNetwork.InRoom || !PhotonNetwork.IsConnectedAndReady)
            yield return null;


        Vector3 RandomPozisyon = new(Random.Range(-7f, 7f), 0, 0);
        PhotonNetwork.Instantiate(OyuncuPrefab.name, RandomPozisyon, Quaternion.identity);


        if (PhotonNetwork.IsMasterClient)
            StartCoroutine(OyuncularinGelmesiniBekle());
    }

    IEnumerator OyuncularinGelmesiniBekle()
    {
        // En az 2 oyuncu olana kadar bekle
        while (PhotonNetwork.CurrentRoom.PlayerCount < 2)
            yield return null;


        photonView.RPC(nameof(GeriSayimSayaciniBaslatRPC), RpcTarget.All);
    }

    [PunRPC]
    public void GeriSayimSayaciniBaslatRPC()
    {
        if (OyunBasladiMi)
            return;

        OyunBasladiMi = true;
        StartCoroutine(GeriSayimSayaci());
    }

    IEnumerator GeriSayimSayaci()
    {
        BekleniyorYazisiText.SetActive(false);
        GeriSayimSayaciText.gameObject.SetActive(true);

        int count = 2;
        while (count > 0)
        {
            GeriSayimSayaciText.text = count.ToString();
            yield return new WaitForSeconds(1f);
            count--;
        }

        GeriSayimSayaciText.text = "BA�LA!";
        yield return new WaitForSeconds(1f);
        GeriSayimSayaciText.gameObject.SetActive(false);

        Oyuncu.HareketEdebilirMi = true;
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        if (PhotonNetwork.IsMasterClient && !OyunBasladiMi && PhotonNetwork.CurrentRoom.PlayerCount == 2)
        {
            photonView.RPC(nameof(GeriSayimSayaciniBaslatRPC), RpcTarget.All);
        }
    }

    void Update()
    {
        if (!OyunBasladiMi)
        {
            bool waiting = PhotonNetwork.CurrentRoom != null && PhotonNetwork.CurrentRoom.PlayerCount < 2;
            BekleniyorYazisiText.SetActive(waiting);
        }
        else
        {
            BekleniyorYazisiText.SetActive(false);
        }
    }


    //SES İSLEMLERİ

    public void SesTercihiDegisti()
    {
        SesKaynagi.mute = !SesToggle.isOn;
        PlayerPrefs.SetInt("SesTercihi", SesToggle.isOn ? 1 : 0);
    }

    public void AyarPaneliIslemleri(bool durum)
    {
        AyarPaneli.SetActive(durum);
    }



    [PunRPC]

    public void RPC_HavuzTamamlandi(string GelenHavuzAdi)
    {
        if (GelenHavuzAdi == "SagHavuz")
            sagHavuzTamam = true;

        if (GelenHavuzAdi == "SolHavuz")
            solHavuzTamam = true;

        if (sagHavuzTamam && solHavuzTamam)
        {
            photonView.RPC(nameof(RPC_KapiyiAc), RpcTarget.AllBuffered);
        }
    }

    [PunRPC]
    public void RPC_KapiyiAc()
    { 
        OrtakKapi.SetActive(false);

    } 

    [PunRPC]

    public void RPC_KazandinizPaneliniGoster()
    {
        KazandinPanel.SetActive(true);
        Oyuncu.HareketEdebilirMi = false; 

        GameObject[] oyuncular = GameObject.FindGameObjectsWithTag("Player");
        foreach(var item in oyuncular)
        {
            PhotonView pv = item.GetComponent<PhotonView>();

            if (pv.IsMine)
            {
                item.GetComponent<Oyuncu>().AnimasyonuDurdur();
            }

            
        }
    }

    public void AnaMenuyeDon()
    {
        PhotonNetwork.LeaveRoom();
        PhotonNetwork.Disconnect();
    }

     public override void OnDisconnected(DisconnectCause cause)
    {
        SceneManager.LoadScene("AnaMenu");
        
    }

}
