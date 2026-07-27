using UnityEngine;

public class SkinManager : MonoBehaviour
{
    public static SkinManager Instance;

    [Header("Daftar Prefab Player Skin")]
    public GameObject[] playerSkins; // isi di Inspector: Skin1, Skin2, Skin3

    [HideInInspector]
    public int selectedSkinIndex = 0; // default skin

    void Awake()
    {
        // Pastikan cuma ada 1 SkinManager yang bertahan antar scene
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // supaya gak hilang saat ganti scene
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Simpan pilihan skin
    public void SetSkin(int index)
    {
        selectedSkinIndex = index;
        Debug.Log($"Skin {index} dipilih!");
    }

    // Ambil prefab skin yang dipilih
    public GameObject GetSelectedSkin()
    {
        return playerSkins[selectedSkinIndex];
    }
}
