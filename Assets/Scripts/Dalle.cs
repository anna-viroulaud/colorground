using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Dalle : MonoBehaviour
{
    public int couleur;
    Rigidbody corps;

    void Start()
    {
        corps = GetComponent<Rigidbody>();
        corps.isKinematic = true;
    }

    public void Colorier(int index, Color teinte)
    {
        couleur = index;
        GetComponent<Renderer>().material.color = teinte;
    }

    public void Tomber()
    {
        corps.isKinematic = false;
        Destroy(gameObject, 3f);
    }
}
