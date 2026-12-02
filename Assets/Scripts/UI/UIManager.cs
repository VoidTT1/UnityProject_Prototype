using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject CurrentUI { get; private set; }

    public bool IsAnyUIOpen => CurrentUI != null;


    public bool TryOpen(GameObject ui)
    {
        if (ui == null)
            return false;


        if (CurrentUI != null)
            return false;

        CurrentUI = ui;
        ui.SetActive(true);

        return true;
    }


    public bool Toggle(GameObject ui)
    {
        if (ui == null)
            return false;


        if (CurrentUI == ui)
        {
            CloseCurrent();
            return true;
        }

        if (CurrentUI != null)
            return false;

        CurrentUI = ui;
        ui.SetActive(true);

        return true;
    }


    public void CloseCurrent()
    {
        if (CurrentUI == null)
            return;

        CurrentUI.SetActive(false);
        CurrentUI = null;
    }
}