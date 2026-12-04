using System;
using UnityEngine;

// Put gameplay on the controller root; the existing OrganicMotion remains on the visual child.
public sealed class SceneOneAwakening : MonoBehaviour
{
    public Transform player, visual, cameraRig, birthMark, exitMarker;
    public Camera sceneCamera;
    public CharacterController character;
    public OrganicMotion organicMotion;
    public Material bodyMaterial;
    public Transform[] tethers;
    public Transform[] anchors;
    public float pullDuration=4.5f, moveSpeed=2.4f;
    public bool autoPreview;
    [Range(0,1)] public float emergence;
    public bool detached;
    Vector3 startPosition, bornPosition;
    Material liveMaterial;
    float awakeTime, yaw=35, pitch=18;
    bool arrived;
    GUIStyle titleStyle, hintStyle;

    void Start()
    {
        startPosition=player.position; bornPosition=startPosition+new Vector3(0,.1f,2.25f);
        if(organicMotion) organicMotion.enabled=false;
        if(character)character.enabled=false;
        if(bodyMaterial) {
            liveMaterial=new Material(bodyMaterial);
            foreach(var r in visual.GetComponentsInChildren<Renderer>())r.sharedMaterial=liveMaterial;
        }
        emergence=0; detached=false;
        Evaluate(0);
    }
    void Update()
    {
        if(!player||!sceneCamera)return;
        awakeTime+=Time.deltaTime;
        if(!detached)
        {
            if(awakeTime>1.8f && (autoPreview||Input.GetKey(KeyCode.Space)))
                emergence=Mathf.MoveTowards(emergence,1,Time.deltaTime/Mathf.Max(.5f,pullDuration));
            Evaluate(emergence);
            if(emergence>=1) {
                detached=true; if(character)character.enabled=true;
                if(organicMotion) { organicMotion.growOnEnable=false;organicMotion.growth=1;organicMotion.enabled=true; }
                foreach(var t in tethers)if(t)t.gameObject.SetActive(false);
            }
        }
        else
        {
            Vector2 input=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
            input=Vector2.ClampMagnitude(input,1);
            Vector3 f=sceneCamera.transform.forward;f.y=0;f.Normalize();
            Vector3 r=sceneCamera.transform.right;r.y=0;r.Normalize();
            Vector3 d=f*input.y+r*input.x;
            if(character)character.Move((d*moveSpeed+Vector3.down*2)*Time.deltaTime);
            if(d.sqrMagnitude>.01f) {
                Quaternion rot=Quaternion.LookRotation(d,Vector3.up);
                // Model faces local -Z; keep the organism's front toward travel.
                player.rotation=Quaternion.Slerp(player.rotation,rot*Quaternion.Euler(0,180,0),Time.deltaTime*4);
            }
            if(Input.GetMouseButton(1)) {yaw+=Input.GetAxis("Mouse X")*2;pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2,8,45);}
            if(exitMarker&&Vector3.Distance(new Vector3(player.position.x,0,player.position.z),new Vector3(exitMarker.position.x,0,exitMarker.position.z))<1.3f)arrived=true;
            if(Input.GetKeyDown(KeyCode.R))Replay();
        }
        UpdateCamera();
    }
    // Shared by the runtime and the editor's deterministic pose validation.
    public void Evaluate(float value)
    {
        float p=Mathf.Clamp01(value),s=p*p*(3-2*p);
        if(!player||!visual)return;
        Vector3 basePos=Application.isPlaying?startPosition:player.position;
        if(!Application.isPlaying) return;
        player.position=Vector3.Lerp(basePos,bornPosition,s);
        float struggle=Mathf.Sin(awakeTime*7)*Mathf.Sin(p*Mathf.PI);
        player.rotation=Quaternion.Euler(struggle*7,struggle*14,Mathf.Sin(p*Mathf.PI)*-18);
        // Squash is on a separate pivot; OrganicMotion owns the .43-scale visual child.
        visual.localScale=Vector3.Lerp(new Vector3(.8372093f,.9302326f,.08139535f),Vector3.one,s);
        visual.localRotation=Quaternion.Euler(Mathf.Sin(p*Mathf.PI)*16,Mathf.Sin(p*Mathf.PI)*23,struggle*4);
        if(liveMaterial) liveMaterial.SetFloat("_Awaken",Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.92f,p)));
        if(birthMark)birthMark.localScale=Vector3.one*Mathf.Lerp(.95f,1.12f,s);
        for(int i=0;i<tethers.Length;i++)
        {
            var tether=tethers[i];if(!tether||i>=anchors.Length||!anchors[i])continue;
            float snapAt=.60f+.35f*i/Mathf.Max(1,tethers.Length-1);
            bool visible=p<snapAt;
            tether.gameObject.SetActive(visible);if(!visible)continue;
            Vector3 a=anchors[i].position;
            float angle=i*2.399963f;
            Vector3 b=player.position+new Vector3(Mathf.Cos(angle)*.25f,Mathf.Sin(angle)*.38f,0);
            Vector3 dir=b-a;tether.position=(a+b)*.5f;
            tether.rotation=Quaternion.FromToRotation(Vector3.up,dir.normalized);
            float radius=Mathf.Lerp(.105f,.018f,p/snapAt);
            tether.localScale=new Vector3(radius,Mathf.Max(.005f,dir.magnitude*.5f),radius);
        }
    }
    void UpdateCamera()
    {
        float p=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.60f,1,emergence));
        Vector3 intro=startPosition+new Vector3(2.7f,1.15f,4.6f);
        Quaternion orbit=Quaternion.Euler(pitch,yaw,0);
        Vector3 follow=player.position+Vector3.up*.28f+orbit*new Vector3(0,0,-2.65f);
        Vector3 desired=Vector3.Lerp(intro,follow,p);
        Vector3 look=player.position+Vector3.up*.20f;
        // Keep follow camera inside the room and away from colliders.
        Vector3 ray=desired-look;
        if(Physics.SphereCast(look,.12f,ray.normalized,out RaycastHit hit,ray.magnitude,1<<0,QueryTriggerInteraction.Ignore))
            desired=look+ray.normalized*Mathf.Max(.35f,hit.distance-.08f);
        sceneCamera.transform.position=Vector3.Lerp(sceneCamera.transform.position,desired,1-Mathf.Exp(-Time.deltaTime*3.5f));
        sceneCamera.transform.rotation=Quaternion.Slerp(sceneCamera.transform.rotation,Quaternion.LookRotation(look-sceneCamera.transform.position),1-Mathf.Exp(-Time.deltaTime*5));
    }
    public void Replay()
    {
        if(character)character.enabled=false;if(organicMotion)organicMotion.enabled=false;
        detached=false;arrived=false;emergence=0;awakeTime=0;
        player.position=startPosition;player.rotation=Quaternion.identity;
        foreach(var t in tethers)if(t)t.gameObject.SetActive(true);
        Evaluate(0);
    }
    void OnGUI()
    {
        if(titleStyle==null){titleStyle=new GUIStyle(GUI.skin.label){fontSize=20,alignment=TextAnchor.MiddleCenter};titleStyle.normal.textColor=new Color(.82f,.86f,.85f);hintStyle=new GUIStyle(titleStyle){fontSize=13};}
        string title=detached?(arrived?"YOU WERE PART OF THIS PLACE":"A BODY OF NO ONE"):(awakeTime<1.8f?"YOU ARE STILL PART OF THE WALL":"HOLD SPACE TO PULL AWAY");
        GUI.Label(new Rect(0,Screen.height-94,Screen.width,30),title,titleStyle);
        string hint=detached?"WASD / Arrow keys  ·  Hold right mouse to look  ·  R to replay":(awakeTime<1.8f?"":"The concrete stretches with you.");
        GUI.Label(new Rect(0,Screen.height-62,Screen.width,24),hint,hintStyle);
        if(!detached&&awakeTime>=1.8f){Color old=GUI.color;GUI.color=new Color(.3f,.8f,.65f,.7f);GUI.DrawTexture(new Rect(Screen.width*.4f,Screen.height-30,Screen.width*.2f*emergence,2),Texture2D.whiteTexture);GUI.color=old;}
    }
    void OnDestroy(){if(liveMaterial)Destroy(liveMaterial);}
}
