using UnityEngine;

[System.Serializable]
public class MapRoom
{
    public GameObject map;
    public GameObject anchor;   
}

public class MapHolderLogic : MonoBehaviour
{
    public static int level = 0;

    public GameObject player;
    public GameObject map0_0, map1_1, map1_2, map1_3, map2_1, map2_2, map3_1,map3_2;
    public GameObject anchor1_1,anchor1_2,anchor1_3,anchor2_1,anchor2_2,anchor3_1,anchor3_2;

    private int loadedLevel;
    private GameObject currentMap;

    void Start()
    {
        level = 0;
        loadedLevel = 0;

        map0_0.SetActive(true);

        map1_1.SetActive(false);
        map1_2.SetActive(false);
        map1_3.SetActive(false);
        map2_1.SetActive(false);
        map2_2.SetActive(false);
        map3_1.SetActive(false);
        map3_2.SetActive(false);

        currentMap = map0_0;
    }

    void Update()
    {
        
        if (level == loadedLevel) return;


        loadedLevel = level;

        if (level == 1)
        {
            int n = Random.Range(0, 3);

            if (n == 0) GoToMap(map1_1, anchor1_1);
            else if (n == 1) GoToMap(map1_2, anchor1_2);
            else GoToMap(map1_3, anchor1_3);
        }
        else if (level == 2)
        {
            int n = Random.Range(0, 2);
            if (n == 0) GoToMap(map2_1, anchor2_1);
            else GoToMap(map2_2, anchor2_2);
        }
        else if (level == 3)
        {
            int n = Random.Range(0, 2);
            if (n == 0) GoToMap(map3_1, anchor3_1);
            else GoToMap(map3_2, anchor3_2);
        }
        else if (level >= 4)
        {
            Debug.Log("Win");
        }
    }

    void GoToMap(GameObject map, GameObject anchor)
    {
        currentMap.SetActive(false);
        map.SetActive(true);
        currentMap = map;

        CharacterController controller = player.GetComponent<CharacterController>();
        controller.enabled = false;

        player.transform.position = anchor.transform.position;
        controller.enabled = true;
    }
}