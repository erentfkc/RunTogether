using Photon.Pun;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviourPun
{
  [SerializeField]int HedefKutuSayisi = 3;
  int MevcutKutuSayisi;
  public string HavuzAdi;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Kutu"))
        {
            KutuTasimaOzelligi KutuOzellik=other.GetComponent<KutuTasimaOzelligi>();
            if (KutuOzellik.tasinabilir)
            {
                KutuOzellik.tasinabilir = false;
                if(other.TryGetComponent<PhotonView>(out var PV))
                {
                    photonView.RPC(nameof(RPC_KutuEklendi),RpcTarget.AllBuffered, PV.ViewID);
                }
            }
        }
    }

    [PunRPC]

    public void RPC_KutuEklendi(int ViewID)
    {
        PhotonView kutuPV = PhotonView.Find(ViewID);
        if(kutuPV.gameObject != null)
        {
            GameObject Kutu= kutuPV.gameObject;

            if(Kutu.TryGetComponent<KutuTasimaOzelligi> (out var Ozellik))
            {
                Ozellik.tasinabilir = false;
            }

            MevcutKutuSayisi ++;
            if(MevcutKutuSayisi >= HedefKutuSayisi)
            {
                GameManager.Instance.photonView.RPC(nameof( GameManager.RPC_HavuzTamamlandi),RpcTarget.MasterClient,HavuzAdi);
            }
        }
            
        
    }
}
