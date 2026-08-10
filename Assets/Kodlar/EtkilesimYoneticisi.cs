using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EtkilesimYoneticisi : MonoBehaviour
{
    [Header("Referanslar")]
    public LineRenderer sabitCizgi; // Eski "cizgi"
    public LineRenderer aktifCizgi; // YENÝ: Sadece fareyi takip edecek çizgi
    public TahtaYoneticisi tahtaYoneticisi;
    private Camera anaKamera;

    [Header("Renk Ayarlarý")]
    public Color normalRenk = Color.white;
    public Color yanlisRenk = Color.red;

    [Header("Geçiþ (Gökkuþaðý) Renkleri")]
    public List<Color> harfRenkleri = new List<Color>()
    {
        Color.red, Color.blue, Color.green,
        new Color(1f, 0.5f, 0f), new Color(0.5f, 0f, 0.5f), Color.cyan
    };

    private List<Transform> secilenHarfler = new List<Transform>();
    private string olusanKelime = "";
    private bool islemBekliyor = false;

    private void Start()
    {
        anaKamera = Camera.main;
        sabitCizgi.positionCount = 0;
        if (aktifCizgi != null) aktifCizgi.positionCount = 0;

        sabitCizgi.startWidth = 0.20f;
        sabitCizgi.endWidth = 0.20f;

        if (aktifCizgi != null)
        {
            aktifCizgi.startWidth = 0.20f;
            aktifCizgi.endWidth = 0.20f;
        }
    }

    private void Update()
    {
        if (islemBekliyor) return;

        if (Input.GetMouseButtonDown(0))
        {
            KelimeyiSifirla();
            HarfKontrol();
        }
        else if (Input.GetMouseButton(0))
        {
            HarfKontrol();
            CizgiyiGuncelle();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            if (!string.IsNullOrEmpty(olusanKelime))
            {
                bool dogruMu = tahtaYoneticisi.KelimeKontrolEt(olusanKelime);

                if (dogruMu)
                {
                    if (SesYoneticisi.Instance != null) SesYoneticisi.Instance.DogruSesiCal();
                    KelimeyiSifirla();
                }
                else
                {
                    if (SesYoneticisi.Instance != null) SesYoneticisi.Instance.YanlisSesiCal();
                    StartCoroutine(YanlisKelimeEfekti());
                }
            }
            else
            {
                KelimeyiSifirla();
            }
        }
    }

    private IEnumerator YanlisKelimeEfekti()
    {
        islemBekliyor = true;

        Gradient kirmiziGradient = new Gradient();
        kirmiziGradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(yanlisRenk, 0f), new GradientColorKey(yanlisRenk, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
        );

        sabitCizgi.colorGradient = kirmiziGradient;
        if (aktifCizgi != null) aktifCizgi.colorGradient = kirmiziGradient;

        foreach (Transform harf in secilenHarfler)
        {
            Image butonArkaPlan = harf.GetComponent<Image>();
            if (butonArkaPlan != null) butonArkaPlan.color = yanlisRenk;
        }

        yield return new WaitForSeconds(0.4f);

        KelimeyiSifirla();
        islemBekliyor = false;
    }

    private void HarfKontrol()
    {
        Vector3 farePozisyonu = anaKamera.ScreenToWorldPoint(Input.mousePosition);
        Collider2D temas = Physics2D.OverlapPoint(farePozisyonu);

        if (temas != null)
        {
            Transform harfObjesi = temas.transform;

            if (!secilenHarfler.Contains(harfObjesi))
            {
                secilenHarfler.Add(harfObjesi);
                string harf = harfObjesi.GetComponentInChildren<TextMeshProUGUI>().text;
                olusanKelime += harf;

                int renkSirasi = (secilenHarfler.Count - 1) % harfRenkleri.Count;
                Color siradakiRenk = harfRenkleri[renkSirasi];

                Image butonArkaPlan = harfObjesi.GetComponent<Image>();
                if (butonArkaPlan != null) butonArkaPlan.color = siradakiRenk;

                if (SesYoneticisi.Instance != null) SesYoneticisi.Instance.HarfSesiCal();
            }
        }
    }

    private void CizgiyiGuncelle()
    {
        if (secilenHarfler.Count > 0)
        {
            // 1. SABÝT ÇÝZGÝ (Sadece kilitlenen harfler arasý)
            if (secilenHarfler.Count > 1)
            {
                sabitCizgi.positionCount = secilenHarfler.Count;
                Gradient sabitGecis = new Gradient();
                GradientColorKey[] sabitRenkler = new GradientColorKey[secilenHarfler.Count];
                GradientAlphaKey[] alphaNoktalari = new GradientAlphaKey[2] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) };

                for (int i = 0; i < secilenHarfler.Count; i++)
                {
                    Vector3 harfPoz = secilenHarfler[i].position;
                    harfPoz.z = 0f;
                    sabitCizgi.SetPosition(i, harfPoz);

                    Color renk = harfRenkleri[i % harfRenkleri.Count];
                    float oran = (float)i / (secilenHarfler.Count - 1);
                    sabitRenkler[i] = new GradientColorKey(renk, oran);
                }
                sabitGecis.SetKeys(sabitRenkler, alphaNoktalari);
                sabitCizgi.colorGradient = sabitGecis;
            }
            else
            {
                sabitCizgi.positionCount = 0;
            }

            // 2. AKTÝF ÇÝZGÝ (Son harften fareye doðru uzanan düz çizgi)
            if (aktifCizgi != null)
            {
                aktifCizgi.positionCount = 2;

                Vector3 sonHarfPoz = secilenHarfler[secilenHarfler.Count - 1].position;
                sonHarfPoz.z = 0f;
                Vector3 farePoz = anaKamera.ScreenToWorldPoint(Input.mousePosition);
                farePoz.z = 0f;

                aktifCizgi.SetPosition(0, sonHarfPoz);
                aktifCizgi.SetPosition(1, farePoz);

                Color sonRenk = harfRenkleri[(secilenHarfler.Count - 1) % harfRenkleri.Count];

                Gradient aktifGecis = new Gradient();
                aktifGecis.SetKeys(
                    new GradientColorKey[] { new GradientColorKey(sonRenk, 0f), new GradientColorKey(sonRenk, 1f) },
                    new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
                );
                aktifCizgi.colorGradient = aktifGecis;
            }
        }
    }

    private void KelimeyiSifirla()
    {
        foreach (Transform harf in secilenHarfler)
        {
            Image butonArkaPlan = harf.GetComponent<Image>();
            if (butonArkaPlan != null) butonArkaPlan.color = normalRenk;
        }

        secilenHarfler.Clear();
        olusanKelime = "";
        sabitCizgi.positionCount = 0;
        if (aktifCizgi != null) aktifCizgi.positionCount = 0;
    }
}