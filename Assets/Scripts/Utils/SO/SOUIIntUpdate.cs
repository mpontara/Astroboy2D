using UnityEngine;
using TMPro;

public class SOUiIntU : MonoBehaviour
{
    public SOInt soInt;
    public TextMeshProUGUI uiTextValue;
    
    void Start()
    {
        uiTextValue.text = soInt.value.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        uiTextValue.text = soInt.value.ToString();
    }
}
