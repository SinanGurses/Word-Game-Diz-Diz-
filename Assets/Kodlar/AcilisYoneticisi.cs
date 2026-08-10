using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AcilisYoneticisi : MonoBehaviour
{
    [Header("Bekleme Süresi")]
    public float ekrandaKalmaSuresi = 3f; // Kaç saniye bekleyeceðini buradan ayarlayabilirsin

    void Start()
    {
        // Sahne açýlýr açýlmaz sayacý baþlat
        StartCoroutine(AnaMenuyeGecis());
    }

    private IEnumerator AnaMenuyeGecis()
    {
        // Belirlediðimiz süre kadar bekle
        yield return new WaitForSeconds(ekrandaKalmaSuresi);

        // Süre dolunca Ana Menü sahnesini yükle
        SceneManager.LoadScene("AnaMenu");
    }
}