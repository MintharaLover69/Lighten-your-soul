using UnityEngine;

public class DeviceChecker : MonoBehaviour
{
    [SerializeField] private string m_DeviceType;

    [SerializeField] private RealUIManager ui;

    private bool hasPlayed;
    // Update is called once per frame
    void Start()
    {
        //Check if the device running this is a console
        if (SystemInfo.deviceType == DeviceType.Console)
        {
            //Change the text of the label
            m_DeviceType = "Console";
        }

        //Check if the device running this is a desktop
        if (SystemInfo.deviceType == DeviceType.Desktop)
        {
            m_DeviceType = "Desktop";
            //ui.isMobile = false;
            ui.isMobile = true;
        }

        //Check if the device running this is a handheld
        if (SystemInfo.deviceType == DeviceType.Handheld)
        {
            m_DeviceType = "Handheld";
            ui.isMobile = true;
        }

        //Check if the device running this is unknown
        if (SystemInfo.deviceType == DeviceType.Unknown)
        {
            m_DeviceType = "Unknown";
        }

        if (!hasPlayed)
        {
            Checker();
        }
    }

    private void Checker()
    {
        hasPlayed = true;
        Debug.Log("Device type : " + m_DeviceType);
    }
}
