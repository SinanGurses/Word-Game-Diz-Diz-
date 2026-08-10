using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PanelAnimasyonu : MonoBehaviour
{
    [Header("Efekt Referansý")]
    public ParticleSystem konfetiEfekti;

    private CanvasGroup cGroup;

    private void Awake()
    {
        // Kodu Canvas Group'a baðlýyoruz
        cGroup = GetComponent<CanvasGroup>();

        // OYUN BAÞLADIÐINDA PANELÝ GÝZLE (Þeffaf ve dokunulmaz yap)
        cGroup.alpha = 0f;
        cGroup.interactable = false;
        cGroup.blocksRaycasts = false;

        // Konfeti ön ýsýtma (Donmayý engeller)
        if (konfetiEfekti != null)
        {
            konfetiEfekti.Play();
            konfetiEfekti.Stop();
            konfetiEfekti.Clear();
        }
    }

    // --- ARTIK PANELÝ AÇMAK ÝÇÝN BU FONKSÝYONU ÇAÐIRACAÐIZ ---
    public void PaneliGoster()
    {
        StartCoroutine(AcilisAnimasyonu());
    }

    // --- SONRAKÝ BÖLÜME GEÇERKEN PANELÝ GÝZLEMEK ÝÇÝN BUNU ÇAÐIRACAÐIZ ---
    public void PaneliGizle()
    {
        cGroup.alpha = 0f;
        cGroup.interactable = false;
        cGroup.blocksRaycasts = false;

        if (konfetiEfekti != null)
        {
            konfetiEfekti.Stop();
            konfetiEfekti.Clear();
        }
    }

    private IEnumerator AcilisAnimasyonu()
    {
        // Paneli görünür ve dokunulabilir yapýyoruz
        cGroup.alpha = 1f;
        cGroup.interactable = true;
        cGroup.blocksRaycasts = true;

        transform.localScale = Vector3.zero;
        float gecenZaman = 0f;
        float animasyonSuresi = 0.4f;

        while (gecenZaman < animasyonSuresi)
        {
            gecenZaman += Time.deltaTime;
            float oran = gecenZaman / animasyonSuresi;
            float yaylanma = Mathf.Sin(oran * Mathf.PI * 0.5f);
            transform.localScale = Vector3.LerpUnclamped(Vector3.zero, Vector3.one, yaylanma);
            yield return null;
        }

        transform.localScale = Vector3.one;

        if (konfetiEfekti != null)
        {
            konfetiEfekti.Play();
        }
    }
}