using UnityEngine;
using Photon.Pun;

public class KolKontrol : MonoBehaviourPun
{
   [SerializeField] AgirlikDengeKontol _AgirlikDengeKontrol;
   bool KolCekildi;

    private void OnTriggerEnter(Collider other)
    {
        if(!photonView.IsMine)return;

        if (other.CompareTag("Player"))
        {
            photonView.RPC(nameof(RPC_KolCekildi), RpcTarget.AllBuffered);
        }
    }
     private void OnTriggerExit(Collider other)
    {
        if(!photonView.IsMine)return;

        if (other.CompareTag("Player"))
        {
            photonView.RPC(nameof(RPC_KolBirkaildi), RpcTarget.AllBuffered);
        }
    }

    [PunRPC]
    public void RPC_KolCekildi()
    {
        KolCekildi = true;
        _AgirlikDengeKontrol.KolCekildiAction();
    }

    [PunRPC]
    public void RPC_KolBirkaildi()
    {
         KolCekildi = false;
        _AgirlikDengeKontrol.KolBirakildiAction();
    }
}
