using Photon.Pun;
using UnityEngine;

public class KapiKontrol : MonoBehaviourPun
{
  [SerializeField] Animator animator;

  [PunRPC]
    public void RPC_KapiAc()
    {
        animator.SetBool("Acik", true);
        
    }

    [PunRPC]
    public void RPC_KapiKapat()
    {
        animator.SetBool("Acik", false);
    }
}
