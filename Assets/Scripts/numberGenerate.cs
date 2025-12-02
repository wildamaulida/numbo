using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class numberGenerate : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        TMP_FontAsset fontFromResources = Resources.Load<TMP_FontAsset>("Fonts & Materials/BOLEH SDF");
        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject obj = new GameObject("number");
            obj.transform.parent = transform.GetChild(i);
            obj.AddComponent<TextMeshProUGUI>();
            obj.transform.localPosition = Vector2.zero;
            obj.transform.localScale = Vector3.one;
            TMP_Text objText = obj.GetComponent<TMP_Text>();
            objText.font = fontFromResources;
            objText.fontMaterial = fontFromResources.material;
            objText.text = (i + 1).ToString();
            objText.fontSize = 66;
            objText.alignment = TextAlignmentOptions.Center;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}