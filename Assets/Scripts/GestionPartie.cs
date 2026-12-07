using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GestionPartie : MonoBehaviour
{
    public GameObject dalle;
    public Transform joueur;
    public int taille = 5;
    public float ecart = 3.6f;
    public float chanceTrou = 1f;

    public int manche;
    public int manchesPourGagner = 10;
    public float tempsManche = 4f;
    public float retraitParManche = 0.8f;
    public float tempsMini = 1f;
    public bool partieTerminee;

    public Text texteCouleur;
    public Text texteManche;
    public Text texteFin;

    string[] noms = { "ROUGE", "BLEU", "VERT", "JAUNE" };
    Color[] couleurs = { Color.red, Color.blue, Color.green, Color.yellow };

    Dalle[] dalles;
    int couleurCible;
    float temps;
    bool enAttente;

    void Start()
    {
        dalles = new Dalle[taille * taille];
        if (texteFin != null)
        {
            texteFin.text = "";
        }
        Remplir(false);
        NouvelleManche();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (partieTerminee)
        {
            return;
        }

        temps = temps - Time.deltaTime;
        Afficher();

        if (temps > 0f)
        {
            return;
        }

        if (enAttente == false)
        {
            FaireTomber();
            enAttente = true;
            temps = 1.5f;
        }
        else
        {
            enAttente = false;
            if (manche >= manchesPourGagner)
            {
                Terminer("Survécu ! " + manche + " manches");
                return;
            }
            Remplir(true);
            tempsManche = tempsManche - retraitParManche;
            if (tempsManche < tempsMini)
            {
                tempsManche = tempsMini;
            }
            NouvelleManche();
        }
    }

    void NouvelleManche()
    {
        manche = manche + 1;
        temps = tempsManche;

        int derniereCouleur = couleurCible;

        int couleurSousJoueur = -1;
        RaycastHit touche;
        if (joueur != null && Physics.Raycast(joueur.position, Vector3.down, out touche, 3f))
        {
            Dalle dessous = touche.collider.GetComponent<Dalle>();
            if (dessous != null)
            {
                couleurSousJoueur = dessous.couleur;
            }
        }

        for (int i = 0; i < 50; i++)
        {
            Dalle d = dalles[Random.Range(0, dalles.Length)];
            if (d != null && d.couleur != derniereCouleur && d.couleur != couleurSousJoueur)
            {
                couleurCible = d.couleur;
                break;
            }
        }
    }

    void FaireTomber()
    {
        for (int i = 0; i < dalles.Length; i++)
        {
            if (dalles[i] != null && dalles[i].couleur != couleurCible)
            {
                dalles[i].Tomber();
                dalles[i] = null;
            }
        }
    }

    void Remplir(bool avecTrous)
    {
        float decalage = (taille - 1) * ecart / 2f;
        for (int i = 0; i < dalles.Length; i++)
        {
            if (dalles[i] == null)
            {
                if (avecTrous && Random.value < chanceTrou)
                {
                    continue;
                }
                int x = i % taille;
                int z = i / taille;
                Vector3 position = new Vector3(x * ecart - decalage, 0f, z * ecart - decalage);
                GameObject objet = Instantiate(dalle, position, Quaternion.identity);
                dalles[i] = objet.GetComponent<Dalle>();
            }
            int index = Random.Range(0, couleurs.Length);
            dalles[i].Colorier(index, couleurs[index]);
        }
    }

    void Afficher()
    {
        if (texteCouleur != null)
        {
            if (enAttente)
            {
                texteCouleur.text = "";
            }
            else
            {
                texteCouleur.text = noms[couleurCible] + " ! " + temps.ToString("0.0");
                texteCouleur.color = couleurs[couleurCible];
            }
        }
        if (texteManche != null)
        {
            texteManche.text = "Manche : " + manche + " / " + manchesPourGagner;
        }
    }

    public void Terminer(string message)
    {
        partieTerminee = true;
        if (texteFin != null)
        {
            texteFin.text = message + "\nR pour rejouer";
        }
        if (texteCouleur != null)
        {
            texteCouleur.text = "";
        }
    }
}
