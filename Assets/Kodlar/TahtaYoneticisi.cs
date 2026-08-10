using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class TahtaYoneticisi : MonoBehaviour
{
    [Header("Referanslar")]
    public BolumVerisi gecerliBolum;
    public GameObject kutuPrefab;
    public Transform bulmacaAlani;

    [Header("Ölçek Ayarlarý")]
    public float kutuBoyutuVeBosluk = 130f;
    public float kenarPayi = 50f;

    private Dictionary<Vector2, GameObject> olusanKutular = new Dictionary<Vector2, GameObject>();
    private List<string> bulunanKelimeler = new List<string>();

    // =========================================================
    // YENÝ: SPAM ENGELLEYÝCÝ ÞALTER
    // =========================================================
    private bool ipucuBekliyor = false;

    public void TahtayiOlustur()
    {
        foreach (Transform cocuk in bulmacaAlani)
        {
            Destroy(cocuk.gameObject);
        }
        olusanKutular.Clear();
        bulunanKelimeler.Clear();
        ipucuBekliyor = false; // Tahta yeniden oluþtuðunda þalteri sýfýrla

        if (gecerliBolum == null || gecerliBolum.yerlesimPlani.Count == 0) return;

        int minX = int.MaxValue;
        int maxX = int.MinValue;
        int minY = int.MaxValue;
        int maxY = int.MinValue;

        foreach (KelimeYerlesimi yerlesim in gecerliBolum.yerlesimPlani)
        {
            for (int i = 0; i < yerlesim.kelime.Length; i++)
            {
                int x = yerlesim.dikeyMi ? yerlesim.baslangicX : yerlesim.baslangicX + i;
                int y = yerlesim.dikeyMi ? yerlesim.baslangicY - i : yerlesim.baslangicY;

                if (x < minX) minX = x;
                if (x > maxX) maxX = x;
                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }
        }

        float gridGenisligi = (maxX - minX + 1);
        float gridYuksekligi = (maxY - minY + 1);
        float merkezX = minX + (gridGenisligi - 1) / 2f;
        float merkezY = minY + (gridYuksekligi - 1) / 2f;

        foreach (KelimeYerlesimi yerlesim in gecerliBolum.yerlesimPlani)
        {
            for (int i = 0; i < yerlesim.kelime.Length; i++)
            {
                int x = yerlesim.dikeyMi ? yerlesim.baslangicX : yerlesim.baslangicX + i;
                int y = yerlesim.dikeyMi ? yerlesim.baslangicY - i : yerlesim.baslangicY;
                Vector2 pozisyon = new Vector2(x, y);

                if (!olusanKutular.ContainsKey(pozisyon))
                {
                    GameObject yeniKutu = Instantiate(kutuPrefab, bulmacaAlani);
                    RectTransform rect = yeniKutu.GetComponent<RectTransform>();

                    float gercekX = (x - merkezX) * kutuBoyutuVeBosluk;
                    float gercekY = (y - merkezY) * kutuBoyutuVeBosluk;

                    rect.anchoredPosition = new Vector2(gercekX, gercekY);

                    TextMeshProUGUI harfYazisi = yeniKutu.GetComponentInChildren<TextMeshProUGUI>();
                    if (harfYazisi != null) harfYazisi.text = "";

                    olusanKutular.Add(pozisyon, yeniKutu);
                }
            }
        }

        RectTransform alanRect = bulmacaAlani.GetComponent<RectTransform>();
        float ekranMaksGenislik = alanRect.rect.width - kenarPayi;
        float ekranMaksYukseklik = alanRect.rect.height - kenarPayi;

        if (ekranMaksGenislik <= 0) ekranMaksGenislik = 800f;
        if (ekranMaksYukseklik <= 0) ekranMaksYukseklik = 800f;

        float bulmacaPikselGenislik = gridGenisligi * kutuBoyutuVeBosluk;
        float bulmacaPikselYukseklik = gridYuksekligi * kutuBoyutuVeBosluk;

        float olcekX = ekranMaksGenislik / bulmacaPikselGenislik;
        float olcekY = ekranMaksYukseklik / bulmacaPikselYukseklik;
        float nihaiOlcek = Mathf.Min(olcekX, olcekY);

        if (nihaiOlcek > 1f) nihaiOlcek = 1f;
        if (nihaiOlcek < 0.4f) nihaiOlcek = 0.4f;

        bulmacaAlani.localScale = new Vector3(nihaiOlcek, nihaiOlcek, 1f);
        alanRect.anchoredPosition = new Vector2(0, alanRect.anchoredPosition.y);
    }

    public void IpucuVer()
    {
        if (gecerliBolum == null) return;

        // =========================================================
        // SPAM KONTROLÜ: Harf henüz uçuyorsa, týklamalarý yoksay!
        // =========================================================
        if (ipucuBekliyor) return;

        foreach (KelimeYerlesimi yerlesim in gecerliBolum.yerlesimPlani)
        {
            if (bulunanKelimeler.Contains(yerlesim.kelime)) continue;

            int bosKutuSayisi = 0;
            GameObject ilkBosKutu = null;
            char acilacakHarf = ' ';

            for (int i = 0; i < yerlesim.kelime.Length; i++)
            {
                int x = yerlesim.dikeyMi ? yerlesim.baslangicX : yerlesim.baslangicX + i;
                int y = yerlesim.dikeyMi ? yerlesim.baslangicY - i : yerlesim.baslangicY;
                Vector2 pozisyon = new Vector2(x, y);

                if (olusanKutular.ContainsKey(pozisyon))
                {
                    GameObject kutu = olusanKutular[pozisyon];
                    TextMeshProUGUI harfYazisi = kutu.GetComponentInChildren<TextMeshProUGUI>();

                    if (harfYazisi != null && string.IsNullOrEmpty(harfYazisi.text))
                    {
                        bosKutuSayisi++;
                        if (ilkBosKutu == null)
                        {
                            ilkBosKutu = kutu;
                            acilacakHarf = yerlesim.kelime[i];
                        }
                    }
                }
            }

            if (ilkBosKutu != null)
            {
                int ipucuBedeli = 10;

                if (AltinYoneticisi.Instance.AltinHarca(ipucuBedeli))
                {
                    // ÞALTERÝ ÝNDÝR (Artýk butona basýlsa da çalýþmayacak)
                    ipucuBekliyor = true;

                    StartCoroutine(HarfUcur(ilkBosKutu, acilacakHarf, 0f));

                    if (bosKutuSayisi == 1)
                    {
                        bulunanKelimeler.Add(yerlesim.kelime);
                        BolumBittiMiKontrolEt();
                    }

                    // Harf kutuya ulaþýp animasyon bitince þalteri geri kaldýr
                    StartCoroutine(IpucuKildiniAc());
                }
                else
                {
                    Debug.Log("Ýpucu almak için altýn yetersiz!");
                }

                return;
            }
        }
    }

    // =========================================================
    // YENÝ: ÝPUCU ÞALTERÝNÝ KALDIRAN ZAMANLAYICI
    // =========================================================
    private IEnumerator IpucuKildiniAc()
    {
        // Uçuþ ve zýplama animasyonu için toplam gereken süre kadar bekle (0.6 saniye)
        yield return new WaitForSeconds(0.6f);
        ipucuBekliyor = false; // Þalter kalktý, tekrar ipucu alýnabilir!
    }


    public bool KelimeKontrolEt(string arananKelime)
    {
        if (gecerliBolum == null) return false;
        if (bulunanKelimeler.Contains(arananKelime)) return false;

        bool kelimeBulundu = false;

        foreach (KelimeYerlesimi yerlesim in gecerliBolum.yerlesimPlani)
        {
            if (yerlesim.kelime == arananKelime)
            {
                kelimeBulundu = true;
                bulunanKelimeler.Add(arananKelime);

                for (int i = 0; i < yerlesim.kelime.Length; i++)
                {
                    int x = yerlesim.dikeyMi ? yerlesim.baslangicX : yerlesim.baslangicX + i;
                    int y = yerlesim.dikeyMi ? yerlesim.baslangicY - i : yerlesim.baslangicY;
                    Vector2 pozisyon = new Vector2(x, y);

                    if (olusanKutular.ContainsKey(pozisyon))
                    {
                        GameObject kutu = olusanKutular[pozisyon];
                        StartCoroutine(HarfUcur(kutu, yerlesim.kelime[i], i * 0.1f));
                    }
                }
                break;
            }
        }

        if (kelimeBulundu)
        {
            BolumBittiMiKontrolEt();
        }

        return kelimeBulundu;
    }

    private void BolumBittiMiKontrolEt()
    {
        if (bulunanKelimeler.Count >= gecerliBolum.yerlesimPlani.Count)
        {
            StartCoroutine(KazanmaPaneliGecikmesi());
        }
    }

    private IEnumerator HarfUcur(GameObject hedefKutu, char harf, float gecikme)
    {
        yield return new WaitForSeconds(gecikme);

        TextMeshProUGUI hedefText = hedefKutu.GetComponentInChildren<TextMeshProUGUI>();

        if (!string.IsNullOrEmpty(hedefText.text) && hedefText.text == harf.ToString())
        {
            StartCoroutine(KutuZiplamaEfekti(hedefKutu.transform));
            yield break;
        }

        GameObject ucanObj = new GameObject("UcanHarf_" + harf);
        ucanObj.transform.SetParent(hedefKutu.transform.parent, false);

        TextMeshProUGUI ucanText = ucanObj.AddComponent<TextMeshProUGUI>();
        ucanText.text = harf.ToString();
        ucanText.font = hedefText.font;
        ucanText.fontSize = hedefText.fontSize;
        ucanText.color = hedefText.color;
        ucanText.alignment = TextAlignmentOptions.Center;

        CarkYoneticisi cark = FindObjectOfType<CarkYoneticisi>();
        Vector3 baslangicPoz;

        if (cark != null)
        {
            baslangicPoz = cark.transform.position;
        }
        else
        {
            baslangicPoz = hedefKutu.transform.position + new Vector3(0, -300f, 0);
        }

        Vector3 bitisPoz = hedefKutu.transform.position;
        ucanObj.transform.position = baslangicPoz;

        float sure = 0.5f;
        float gecenZaman = 0f;

        while (gecenZaman < sure)
        {
            gecenZaman += Time.deltaTime;
            float oran = gecenZaman / sure;
            float yumusatma = 1f - Mathf.Pow(1f - oran, 3f);

            ucanObj.transform.position = Vector3.Lerp(baslangicPoz, bitisPoz, yumusatma);
            yield return null;
        }

        Destroy(ucanObj);
        hedefText.text = harf.ToString();

        StartCoroutine(KutuZiplamaEfekti(hedefKutu.transform));
    }

    private IEnumerator KutuZiplamaEfekti(Transform kutuTransform)
    {
        Vector3 orijinalBoyut = kutuTransform.localScale;
        Vector3 buyukBoyut = orijinalBoyut * 1.25f;

        float sure = 0.1f;
        float zaman = 0;

        while (zaman < sure)
        {
            zaman += Time.deltaTime;
            kutuTransform.localScale = Vector3.Lerp(orijinalBoyut, buyukBoyut, zaman / sure);
            yield return null;
        }

        zaman = 0;
        while (zaman < sure)
        {
            zaman += Time.deltaTime;
            kutuTransform.localScale = Vector3.Lerp(buyukBoyut, orijinalBoyut, zaman / sure);
            yield return null;
        }

        kutuTransform.localScale = orijinalBoyut;
    }

    private IEnumerator KazanmaPaneliGecikmesi()
    {
        yield return new WaitForSeconds(1.2f);

        int bolumOdulu = 25;

        if (AltinYoneticisi.Instance != null)
        {
            AltinYoneticisi.Instance.AltinKazan(bolumOdulu);
        }

        SeviyeYoneticisi seviyeYonetici = FindObjectOfType<SeviyeYoneticisi>();
        if (seviyeYonetici != null && seviyeYonetici.kazandinPaneli != null)
        {
            seviyeYonetici.kazandinPaneli.GetComponent<PanelAnimasyonu>().PaneliGoster();
        }
    }
}