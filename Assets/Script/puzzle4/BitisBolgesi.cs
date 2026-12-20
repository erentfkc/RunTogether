using Photon.Pun;
using UnityEngine;

public class BitisBolgesi : MonoBehaviour
{
    int OyuncuSayisi = 0;
    bool KazandinPaneliGosterildi;


    private void OnTriggerEnter(Collider other)
    {
        if(KazandinPaneliGosterildi)return;

        if (other.CompareTag("Player"))
        {
            OyuncuSayisi++;

            if(PhotonNetwork.IsMasterClient && OyuncuSayisi >= PhotonNetwork.CurrentRoom.MaxPlayers)
            {
                KazandinPaneliGosterildi = true;

                GameManager.Instance.photonView.RPC(nameof(GameManager.RPC_KazandinizPaneliniGoster),RpcTarget.All);
            }
        }
    }
} 
