using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class mainMENUcontroller : MonoBehaviour
{
    public GameObject start3DBtn;
    private Vector3 sOgPos;
    public GameObject options3DBtn;
    private Vector3 oOgPos;
    public GameObject quit3DBtn;
    private Vector3 qOgPos;
    public GameObject back3DBtn;
    private Vector3 bOgPos;
    public GameObject musicSlider;
    private Vector3 mSliderOgScl;
    public GameObject sfxSlider;
    private Vector3 sSliderOgScl;
    public GameObject musicKnub;
    private Vector3 mKnubOgPos;
    public GameObject sfxKnub;
    private Vector3 sKnubOgPos;

    public Material submitedMaterial;
    public Material defaultColor;
    public Material yellow;
    public Material blue;
    public Material red;
    GameObject selected;

    public void LoadScene(string sceneName)
    {
        DelayedLoadScene(0.25f,sceneName);
        //SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        DelayedLoadScene(0.25f,"quit");
    }

    public void ShineSelected()
    {
        if(selected.name == "Play")
        {
            foreach (Collider c in start3DBtn.GetComponentsInChildren<BoxCollider>())
            {
                c.isTrigger = false;
            }
        }
        else if (selected.name == "Options")
        {
            foreach (Collider c in options3DBtn.GetComponentsInChildren<BoxCollider>())
            {
                c.isTrigger = false;
            }
        }
        else if (selected.name == "Quit")
        {
            foreach (Collider c in quit3DBtn.GetComponentsInChildren<BoxCollider>())
            {
                c.isTrigger = false;
            }
        }
        if(selected.name == "Back")
        {
            foreach (Collider c in back3DBtn.GetComponentsInChildren<BoxCollider>())
            {
                c.isTrigger = false;
            }
        }
    }

    public void DelayedLoadScene(float time, string sceneName)
    {
        StartCoroutine(DelayLoadRoutine(time, sceneName));
    }

    private IEnumerator DelayLoadRoutine(float time, string sceneName)
    {
        yield return new WaitForSeconds(time);
        if(sceneName == "quit")
        {
            Application.Quit();
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    public void Start()
    {
        if(start3DBtn) sOgPos = start3DBtn.transform.position;
        if(options3DBtn) oOgPos = options3DBtn.transform.position;
        if(quit3DBtn) qOgPos = quit3DBtn.transform.position;
        if(back3DBtn) bOgPos = back3DBtn.transform.position;
        if(musicSlider) mSliderOgScl = musicSlider.transform.localScale;
        if(sfxSlider) sSliderOgScl = sfxSlider.transform.localScale;
    }

    public void FixedUpdate()
    {
        selected = EventSystem.current.currentSelectedGameObject;
        if (selected == null) return;
        // play 3d btn
        if(start3DBtn != null){
                if(selected.name != "Play")
            {
                start3DBtn.transform.position = sOgPos;
                foreach (Renderer r in start3DBtn.GetComponentsInChildren<Renderer>())
                {
                    r.material = defaultColor;
                }
            } 
            else
            {
                foreach (Renderer r in start3DBtn.GetComponentsInChildren<Renderer>())
                {
                    r.material = yellow;
                }
                Vector3 newPos = sOgPos;
                newPos.y = 0;
                newPos.z += 0.1f;
                start3DBtn.transform.position = newPos;
            }
        }
        // options 3d btn
        if(options3DBtn != null){
            if(selected.name != "Options")
            {
                if(options3DBtn == null) return;
                options3DBtn.transform.position = oOgPos;
                foreach (Renderer r in options3DBtn.GetComponentsInChildren<Renderer>())
                {
                    r.material = defaultColor;
                }
            }
            else
            {
                if(options3DBtn == null) return;
                foreach (Renderer r in options3DBtn.GetComponentsInChildren<Renderer>())
                {
                    r.material = blue;
                }  
                Vector3 newPos = oOgPos;
                newPos.y = 0;
                newPos.z = -2.35f;
                options3DBtn.transform.position = newPos;
            }
        }
        // quit 3d btn
        if(quit3DBtn != null){
            if(selected.name != "Quit")
            {
                if(quit3DBtn == null) return;
                quit3DBtn.transform.position = qOgPos;
                foreach (Renderer r in quit3DBtn.GetComponentsInChildren<Renderer>())
                {
                    r.material = defaultColor;
                }  
            }
            else
            {
                if(quit3DBtn == null) return;
                foreach (Renderer r in quit3DBtn.GetComponentsInChildren<Renderer>())
                {
                    r.material = red;
                }  
                Vector3 newPos = qOgPos;
                newPos.y = 0;
                newPos.z = -3.05f;
                quit3DBtn.transform.position = newPos;
            }
        }
        
        // bat 3d btn
        if(back3DBtn != null){
            if(selected.name != "Back")
            {
                if(back3DBtn == null) return;
                back3DBtn.transform.position = bOgPos;
                foreach (Renderer r in back3DBtn.GetComponentsInChildren<Renderer>())
                {
                    r.material = defaultColor;
                }  
            }
            else
            {
                if(back3DBtn == null) return;
                back3DBtn.transform.position = bOgPos;
                foreach (Renderer r in back3DBtn.GetComponentsInChildren<Renderer>())
                {
                    r.material = red;
                }
                Vector3 newPos = bOgPos;
                newPos.y = 0.25f;
                newPos.z = -2.25f;
                back3DBtn.transform.position = newPos;
            }
        }
    }
}