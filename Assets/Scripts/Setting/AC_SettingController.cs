using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AC_SettingController : MonoBehaviour
{
    public float playerSpeed = 10;
    public float enemySpeed = 1;

    public float PickUpXRotation = 15;
    public float PickUpYRotation = 30;
    public float PickUpZRotation = 45;

    public int PickUpTarget = 10;

    public static AC_SettingController Instance { get; private set; }

    // Start is called before the first frame update
    void Start()
    {
        if (PlayerPrefs.HasKey("PlayerSpeed"))
        {
            playerSpeed = PlayerPrefs.GetFloat("PlayerSpeed", 10f);
        }

     


    }

    // Update is called once per frame
    void Update()
    {

    }

}