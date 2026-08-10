using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class CarkYoneticisi : MonoBehaviour
{
    public BolumVerisi gecerliBolum;
    public GameObject harfButonPrefab;
    public Transform carkMerkezi;
    public float carkYaricapi = 200f;

    // Mevcut harf butonlarýný ve harfleri hafýzada tutuyoruz
    private List<GameObject> olusanButonlar = new List<GameObject>();
    private List<char> mevcutHarfler = new List<char>();

    public void HarfleriDiz()
    {
        // Önceki harfleri temizle
        foreach (GameObject btn in olusanButonlar) Destroy(btn);
        olusanButonlar.Clear();
        mevcutHarfler.Clear();

        if (gecerliBolum == null) return;

        // Harfleri listeye al
        string anaKelime = gecerliBolum.harfler.ToUpper();
        foreach (char h in anaKelime) mevcutHarfler.Add(h);

        ButonlariEkranaYerlestir();
    }

    private void ButonlariEkranaYerlestir()
    {
        float aciAdimi = 360f / mevcutHarfler.Count;

        for (int i = 0; i < mevcutHarfler.Count; i++)
        {
            float aci = i * aciAdimi * Mathf.Deg2Rad;
            Vector3 pozisyon = new Vector3(Mathf.Cos(aci), Mathf.Sin(aci), 0) * carkYaricapi;

            GameObject yeniButon = Instantiate(harfButonPrefab, carkMerkezi);
            yeniButon.transform.localPosition = pozisyon;

            // Harfi yazdýr
            TextMeshProUGUI harfMetni = yeniButon.GetComponentInChildren<TextMeshProUGUI>();
            if (harfMetni != null) harfMetni.text = mevcutHarfler[i].ToString();

            olusanButonlar.Add(yeniButon);
        }
    }

    // =========================================================
    // 6. ADIM: KARIÞTIRMA (SHUFFLE) SÝSTEMÝ
    // =========================================================
    public void Karistir()
    {
        if (mevcutHarfler.Count == 0) return;

        // 1. Algoritma: Fisher-Yates Karýþtýrma (Harflerin yerini rastgele deðiþtirir)
        for (int i = mevcutHarfler.Count - 1; i > 0; i--)
        {
            int rastgeleIndeks = Random.Range(0, i + 1);
            char gecici = mevcutHarfler[i];
            mevcutHarfler[i] = mevcutHarfler[rastgeleIndeks];
            mevcutHarfler[rastgeleIndeks] = gecici;
        }

        // 2. Harfleri butonlara yeniden ata ve kýsa bir animasyon oynat
        for (int i = 0; i < olusanButonlar.Count; i++)
        {
            TextMeshProUGUI harfMetni = olusanButonlar[i].GetComponentInChildren<TextMeshProUGUI>();
            if (harfMetni != null)
            {
                harfMetni.text = mevcutHarfler[i].ToString();
                // Harf deðiþirken minik bir tepki versin (Zýplama efekti)
                StartCoroutine(ButonTepkiEfekti(olusanButonlar[i].transform));
            }
        }

        // 3. Çarkýn kendisini de hafifçe döndürerek karýþtýðýný hissettir
        StartCoroutine(CarkiDondur());
    }

    private System.Collections.IEnumerator ButonTepkiEfekti(Transform btn)
    {
        btn.localScale = Vector3.one * 0.8f;
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 5f;
            btn.localScale = Vector3.Lerp(btn.localScale, Vector3.one, t);
            yield return null;
        }
        btn.localScale = Vector3.one;
    }

    private System.Collections.IEnumerator CarkiDondur()
    {
        Quaternion baslangicRot = carkMerkezi.rotation;
        Quaternion hedefRot = Quaternion.Euler(0, 0, carkMerkezi.eulerAngles.z + 360f); // Tam tur dön

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 3f; // Dönme hýzý
            carkMerkezi.rotation = Quaternion.Lerp(baslangicRot, hedefRot, t);
            yield return null;
        }
    }
}