using Photon.Pun;
using UnityEngine;


public class AgirlikDengeKontol : MonoBehaviourPun
{
    [SerializeField] Transform PlatformA;
    [SerializeField] Rigidbody PlatformB_Rb;


    [SerializeField] Transform YukariPozisyon;

    Vector3 OrjinalPozA;
    Vector3 OrjinalPozB;

    Vector3 HedefPozisyonA;
    Vector3 HedefPozisyonB;

    [SerializeField] float HareketHizi = 1f;
    bool OyuncuUstundeMi;
    bool AsansorKoluAktifMi;
    void Start()
    {
        OrjinalPozA = PlatformA.position;
        OrjinalPozB = PlatformB_Rb.position;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            photonView.RPC(nameof(RPC_OyuncuCikti), RpcTarget.All);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            photonView.RPC(nameof(RPC_OyuncuIndi), RpcTarget.All);
        }
    }

    [PunRPC]
    public void RPC_OyuncuCikti() => OyuncuUstundeMi = true;

    [PunRPC]
    public void RPC_OyuncuIndi() => OyuncuUstundeMi = false;

    private void FixedUpdate()
    {
        if (AsansorKoluAktifMi)
        {
            HedefPozisyonB = YukariPozisyon.position;
            HedefPozisyonA = OrjinalPozA;

            OyuncuUstundeMi = false;
        }
        else if(OyuncuUstundeMi)
        {
            HedefPozisyonA = OrjinalPozA + Vector3.down * 0.5f;
            HedefPozisyonB =YukariPozisyon.position;
        }
        else
        {
           HedefPozisyonA = OrjinalPozA;
           HedefPozisyonB = OrjinalPozB;
        }

        PlatformA.position = Vector3.MoveTowards(PlatformA.position,HedefPozisyonA,HareketHizi * Time.fixedDeltaTime); 

        PlatformB_Rb.MovePosition(Vector3.MoveTowards(PlatformB_Rb.position,HedefPozisyonB , HareketHizi * Time.fixedDeltaTime));
    }

    public void KolCekildiAction()
    {
        OyuncuUstundeMi = false;
        AsansorKoluAktifMi = true;
    }
   
    public void KolBirakildiAction()
    {
        AsansorKoluAktifMi = false;
    }
}
