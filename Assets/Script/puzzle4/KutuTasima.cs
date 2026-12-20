using Photon.Pun;
using UnityEngine;
using UnityEngine.InputSystem;

public class KutuTasima : MonoBehaviourPun
{
    [SerializeField] Transform TasimaPozisyonu;
    [SerializeField] float TasimaMesafesi = 2f;
    public LayerMask KutuLayer;

    [SerializeField] AudioSource SesKaynagi;
    [SerializeField] AudioClip TasimaSesi;

    GameObject EldekiKutu = null;
    InputAction TasimaInput;

    void Start()
    {
        if (photonView.IsMine)
        {
            TasimaInput = InputSystem.actions.FindAction("Tasi");
            TasimaInput?.Enable();

        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!photonView.IsMine) return;

        if (TasimaInput != null && TasimaInput.WasPerformedThisFrame())
        {
            if (EldekiKutu == null)
            {
                Collider[] kutular = Physics.OverlapSphere(transform.position + transform.forward * TasimaMesafesi / 2f, 0.75f, KutuLayer);

                if (kutular.Length > 0)
                {
                    GameObject Kutu = kutular[0].gameObject;
                    photonView.RPC(nameof(RPC_TasimaBaslat), RpcTarget.AllBuffered, Kutu.GetPhotonView().ViewID);
                }
            }
        }
        else
        {
            photonView.RPC(nameof(RPC_TasimaBitti), RpcTarget.AllBuffered);
        }
    }

    [PunRPC]

    public void RPC_TasimaBaslat(int KutuViewID)
    {
        PhotonView KutuPV = PhotonView.Find(KutuViewID);

        if (KutuPV != null && KutuPV.gameObject != null)
        {
            KutuTasimaOzelligi KutuOzellik = KutuPV.GetComponent<KutuTasimaOzelligi>();

            if (!KutuOzellik.tasinabilir) return;

            EldekiKutu = KutuPV.gameObject;
            EldekiKutu.transform.SetParent(TasimaPozisyonu);

            EldekiKutu.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            if (EldekiKutu.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.isKinematic = true;
            }

            SesKaynagi.PlayOneShot(TasimaSesi);

        }
    }


    [PunRPC]

    public void RPC_TasimaBitti()
    {
        if (EldekiKutu != null)
        {
            EldekiKutu.transform.SetParent(null);

            if (EldekiKutu.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.isKinematic = false;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            SesKaynagi.PlayOneShot(TasimaSesi);
            EldekiKutu = null;
        }
    }
}
