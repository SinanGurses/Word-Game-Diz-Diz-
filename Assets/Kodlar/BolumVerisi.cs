using UnityEngine;
using System.Collections.Generic;

// Kelimelerin tahtadaki yerini belirleyen özel yapý
[System.Serializable]
public class KelimeYerlesimi
{
    public string kelime;      // Örn: KALE
    public int baslangicX;     // Yatay pozisyon (0'dan baþlar)
    public int baslangicY;     // Dikey pozisyon (0'dan baþlar)
    public bool dikeyMi;       // Ýþaretliyse aþaðý doðru, boþsa saða doðru yazar
}

[CreateAssetMenu(fileName = "YeniBolum", menuName = "KelimeOyunu/Bolum Olustur")]
public class BolumVerisi : ScriptableObject
{
    [Header("Bölüm Temel Bilgileri")]
    public string bolumAdi;
    public string harfler;

    [Header("Çengel Bulmaca Yerleþim Planý")]
    // Eski basit liste yerine artýk bu geliþmiþ yerleþim planýný kullanacaðýz
    public List<KelimeYerlesimi> yerlesimPlani;
}