
using Photon.Pun;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Lumin;
using UnityEngine.UI;


public class Oyuncu : MonoBehaviourPunCallbacks
{
    [Header("Hareket Ayarlari")]
    public float YurumeHizi = 5f;
    public static bool HareketEdebilirMi = false;

    [Header("Donus Ayarlari")]
    public float MouseHassasiyeti = 0.5f;
    public float KameraDikeySinir = 40f;

    [Header("Takip ve UI")]
    public Transform KameraTakipNoktasi;  
    public Transform CanvasObjesi;  

    [Header("Nickname UI")]
    [SerializeField] TextMeshProUGUI OyuncuIsimi;  

    private Vector2 HareketInput;
    private Vector2 DonusInput;
    private float KameraSinir = 0f;

    private InputAction Hareket_AC;
    private InputAction Donus_AC;

    [SerializeField] Animator _Animator;

    Camera mainCamera;
    public float TakipHizi = 10f; 

    private void Start()
    {      

        if (OyuncuIsimi != null && photonView != null)
        {
            OyuncuIsimi.text = photonView.Owner.NickName;
        }

        if (photonView.IsMine)
        {   
            KameraAyarla();
            Hareket_AC = InputSystem.actions.FindAction("Move");
            Donus_AC = InputSystem.actions.FindAction("Look");
            Hareket_AC?.Enable();
            Donus_AC?.Enable();
        }
        else
        {
            mainCamera = Camera.main;
        }    
    }

    void KameraAyarla()
    {
        mainCamera = Camera.main;

        mainCamera.transform.SetPositionAndRotation(KameraTakipNoktasi.position,KameraTakipNoktasi.rotation);
    }

    private void LateUpdate()
    {
       if(photonView.IsMine && mainCamera !=null && KameraTakipNoktasi != null)
        {
            mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position,KameraTakipNoktasi.position, Time.deltaTime * TakipHizi);

          Vector3 MevcutAci = mainCamera.transform.rotation.eulerAngles;
          Vector3 HedefAci = KameraTakipNoktasi.rotation.eulerAngles;

          float Donus =Mathf.LerpAngle(MevcutAci.y,HedefAci.y,Time.deltaTime *TakipHizi);

          mainCamera.transform.rotation = Quaternion.Euler(MevcutAci.x,Donus, MevcutAci.z);
        }

        if(CanvasObjesi != null && mainCamera != null)
        {
            Vector3 KameraBakisYonu = (CanvasObjesi.position - mainCamera.transform.position).normalized;
            CanvasObjesi.forward = KameraBakisYonu;
        }
    }

    

    private void Update()
    {
        if (!photonView.IsMine || !HareketEdebilirMi) return;

        HareketInput = Hareket_AC?.ReadValue<Vector2>() ?? Vector2.zero;
        DonusInput = Donus_AC?.ReadValue<Vector2>() ?? Vector2.zero;

        
        transform.Rotate(0f, DonusInput.x * MouseHassasiyeti, 0f);

        
        KameraSinir = Mathf.Clamp(KameraSinir - DonusInput.y * MouseHassasiyeti, -KameraDikeySinir, KameraDikeySinir);
        if (KameraTakipNoktasi != null)
            KameraTakipNoktasi.localEulerAngles = new Vector3(KameraSinir, 0f, 0f);        


            bool IleriGidiyor = HareketInput.y > 0.5f && Mathf.Abs(HareketInput.x) < 0.1f ;
        if (IleriGidiyor)
        {
            transform.position += Time.deltaTime * YurumeHizi * transform.forward;
            _Animator.SetFloat("Speed", 1);
        }
        else
        {
            _Animator.SetFloat("Speed", 0 );
        }
    } 

    public void AnimasyonuDurdur()
    {
        _Animator.SetFloat("Speed", 0);
    }  
    
}
