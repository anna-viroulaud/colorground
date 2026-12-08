using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class Joueur : MonoBehaviour
{
    Rigidbody corps;
    AudioSource audioSource;
    float vitesse = 6f;
    float forceSaut = 6f;
    public GestionPartie gestion;
    public Transform brasGauche;
    public Transform brasDroit;
    public float douceur = 10f;
    public AudioClip sonSaut;
    public AudioClip sonChute;
    public AudioClip sonAmbiance;

    void Start()
    {
        corps = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        if (sonAmbiance != null && audioSource != null)
        {
            audioSource.clip = sonAmbiance;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 vitesseActuelle = corps.linearVelocity;
        vitesseActuelle.x = horizontal * vitesse;
        vitesseActuelle.z = vertical * vitesse;
        corps.linearVelocity = vitesseActuelle;

        Vector3 direction = new Vector3(horizontal, 0f, vertical);
        if (horizontal != 0f || vertical != 0f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        bool estAuSol = Physics.Raycast(transform.position, Vector3.down, 1.4f);

        if (Input.GetButtonDown("Jump") && estAuSol)
        {
            corps.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
            if (sonSaut != null && audioSource != null)
            {
                audioSource.PlayOneShot(sonSaut);
            }
        }

        float angle = 20f;
        if (estAuSol == false)
        {
            angle = 150f;
        }
        if (brasGauche != null)
        {
            Quaternion voulu = Quaternion.Euler(0f, 0f, -angle);
            brasGauche.localRotation = Quaternion.Lerp(brasGauche.localRotation, voulu, douceur * Time.deltaTime);
        }
        if (brasDroit != null)
        {
            Quaternion voulu = Quaternion.Euler(0f, 0f, angle);
            brasDroit.localRotation = Quaternion.Lerp(brasDroit.localRotation, voulu, douceur * Time.deltaTime);
        }
    }

    void OnTriggerEnter(Collider autre)
    {
        if (gestion == null || gestion.partieTerminee)
        {
            return;
        }
        if (autre.CompareTag("Chute"))
        {
            if (sonChute != null && audioSource != null)
            {
                audioSource.PlayOneShot(sonChute);
            }
            gestion.Terminer("Tombé ! Manche " + gestion.manche);
        }
    }
}
