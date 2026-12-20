using Photon.Pun;
using Unity.VisualScripting;
using UnityEngine;

public class MakaraVincSistemi : MonoBehaviourPun
{
    [SerializeField] Transform Kup;
    [SerializeField] Transform HedefYukseklik;
    [SerializeField] Transform MakaraUcu;
    [SerializeField] Rigidbody Rb;
    [SerializeField] LineRenderer Ip;

    [Header("-----AYARLAR-----")]
    public float YukselmeHizi = 10;
    public float DonmeHizi = 180;

    bool OyuncuIcerdeMi;
    bool Aktif;


    void Update()
    {
        if (OyuncuIcerdeMi)
        {
            transform.Rotate(Vector3.up, DonmeHizi * Time.deltaTime);
        }

        if (!photonView.IsMine) return;

        if (Aktif && Kup != null && HedefYukseklik != null)
        {
            Kup.position = Vector3.MoveTowards(Kup.position, HedefYukseklik.position, YukselmeHizi * Time.deltaTime);
        }

    }

    private void LateUpdate()
    {
        Ip.SetPosition(0, MakaraUcu.position);
        Ip.SetPosition(1, Kup.position);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OyuncuIcerdeMi = true;
            if (!Aktif)
            {
                photonView.RPC(nameof(RPC_VincBaslat));
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OyuncuIcerdeMi = false;


            photonView.RPC(nameof(RPC_VincDurdur));

        }
    }



    [PunRPC]

    public void RPC_VincBaslat()
    {
        Aktif = true;
        Rb.isKinematic = true;
        Rb.useGravity = false;
    }

    [PunRPC]

    public void RPC_VincDurdur()
    {
        Aktif = false;
        Rb.isKinematic = false;
        Rb.useGravity = true;
    }

}

