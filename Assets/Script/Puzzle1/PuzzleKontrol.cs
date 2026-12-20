using System;
using Photon.Pun;
using Unity.VisualScripting;
using UnityEngine;

public class PuzzleKontrol : MonoBehaviourPun
{
   [SerializeField] Animator KapiAnimator;
   [SerializeField] PhotonView KapiPhotonView;

   int KapiAcilmaSayisi= 0;

   bool KolKullanildi;

   public enum PuzzleTipi {Dugme, Kol}
   public PuzzleTipi  _PuzzleTipi;



   private void OnTriggerEnter(Collider other)
    {
        if(!other.gameObject.CompareTag("Player"))return;

        if(_PuzzleTipi == PuzzleTipi.Dugme)
        {
            KapiIslemi(true);

        }
        else if(_PuzzleTipi == PuzzleTipi.Kol && !KolKullanildi)
        {
            KapiIslemi(true);
            KolKullanildi = true;

        }
    }
   private void OnTriggerExit(Collider other)
    {
        if(!other.gameObject.CompareTag("Player"))return;

        if(_PuzzleTipi == PuzzleTipi.Dugme)
        {
           KapiIslemi(false);

        }
        else if(_PuzzleTipi == PuzzleTipi.Kol)
        {
            KapiIslemi(false);
        }
    }

    void KapiIslemi(bool durum)
    {
        if (durum)
        {
            KapiAcilmaSayisi ++;
        if(KapiAcilmaSayisi ==1 && photonView != null)
        {
           // photonView.RPC(nameof(RPC_KapiAc), RpcTarget.All);
            KapiAnimator.SetBool("Acik", true);
        }

        }
        else
        {
            KapiAcilmaSayisi--;
        if(KapiAcilmaSayisi <= 0)
        {
            KapiAcilmaSayisi = 0;
            if(photonView != null)
            {
              // photonView.RPC(nameof(RPC_KapiKapat), RpcTarget.All);
               KapiAnimator.SetBool("Acik", false);
            }
        }
        }
    }

   
  /*  
    [PunRPC]
    public void RPC_KapiAc()
    {
        KapiAnimator.SetBool("Acik", true);
        
    }

    [PunRPC]
    public void RPC_KapiKapat()
    {
        KapiAnimator.SetBool("Acik", false);
    } */

    

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
