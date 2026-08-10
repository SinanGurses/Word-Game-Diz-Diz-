using UnityEngine;
using TMPro;

public class AltinYoneticisi : MonoBehaviour
{
    public static AltinYoneticisi Instance;

    [Header("Arayüz")]
    public TextMeshProUGUI altinSayaciYazisi;

    private int mevcutAltin;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        // Oyuna ilk defa girenlere baþlangýç hediyesi
        mevcutAltin = PlayerPrefs.GetInt("OyuncuAltini", 250);

        // Güvenlik: Eðer oyuncu bir þekilde 999'dan fazla altýna sahipse onu 999'a çek
        if (mevcutAltin > 999) mevcutAltin = 999;

        SayaciGuncelle();
    }

    public void AltinKazan(int miktar)
    {
        mevcutAltin += miktar;

        // =========================================================
        // KESÝN ÇÖZÜM: MAKSÝMUM ALTIN SINIRI (999)
        // =========================================================
        if (mevcutAltin > 999)
        {
            mevcutAltin = 999;
        }

        PlayerPrefs.SetInt("OyuncuAltini", mevcutAltin);
        SayaciGuncelle();
    }

    public bool AltinHarca(int miktar)
    {
        if (mevcutAltin >= miktar) // Parasý yetiyorsa
        {
            mevcutAltin -= miktar;
            PlayerPrefs.SetInt("OyuncuAltini", mevcutAltin);
            SayaciGuncelle();
            return true; // Ýþlem baþarýlý
        }
        else // Parasý yetmiyorsa
        {
            Debug.Log("Yetersiz Altýn!");
            return false; // Ýþlem baþarýsýz
        }
    }

    private void SayaciGuncelle()
    {
        if (altinSayaciYazisi != null)
        {
            altinSayaciYazisi.text = mevcutAltin.ToString();
        }
    }
}