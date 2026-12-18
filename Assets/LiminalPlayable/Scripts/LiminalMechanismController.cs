using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public sealed class LiminalMechanismController : MonoBehaviour
{
    public enum Phase { Dormant, Forming, FreeUpper, Arming, Falling, Settling, FreeLower, EdgeFalling, FreeSecret, FreeGallery, FreeAftermath }
    public Phase phase;
    public Camera playerCamera;
    public CharacterController capsule;
    public Transform body;
    public LiminalFloor field;
    public LiminalWeather weather;
    public Vector3 birthPoint=new Vector3(0,0,-8), mechanismPoint=new Vector3(0,0,4);
    public float formationSeconds=4.5f, mechanismHoldSeconds=1.1f, fallSeconds=2.8f, settleSeconds=.65f, speed=2.4f;
    public float triggerRadius=2.0f;
    public bool thirdPerson=true, readDeviceInput=true;
    [Range(0,1)] public float life, mechanismProgress;
    public bool IsLower { get { return phase==Phase.FreeLower || phase==Phase.Settling; } }
    public bool ControlsUnlocked { get { return phase==Phase.FreeUpper||phase==Phase.FreeLower||phase==Phase.FreeSecret||phase==Phase.FreeGallery||phase==Phase.FreeAftermath; } }
    Vector2 moveInput,lookInput;
    bool spaceHeld, usingGamepad;
    float triggerPressure;
    float lastGrounded=-10,jumpBufferedUntil=-10;
    bool jumpRequested,automaticQuake;
    public float eyeHeight=1.85f,jumpHeight=1.0f;
    public float QuakeStrength {get;private set;}
    float yaw,pitch=8,verticalSpeed,stateTime;
    Quaternion gravityFrame=Quaternion.identity,fallRotationStart,fallRotationEnd,fallFrameEnd,eyeRotationStart;
    Vector3 fallStart,fallEnd,eyeStart,eyeEnd,lastFoot;
    SkinnedMeshRenderer[] skins;
    Transform[] pieces;
    Vector3[] piecePositions,pieceScales;
    Quaternion[] pieceRotations;
    int supportIndex=-1;
    GUIStyle textStyle,smallStyle;
    string failure;
    public LiminalFinalPresentation presentation;
    public SceneTwoLivingConcrete chapterTwo;
    public bool startOnOtherSide;
    public int startShowcaseChapter;
    public LiminalShowcaseJourney journey;

    // Also usable by gamepad adapters and the editor's end-to-end input test.
    public bool Responding{
        get{
            if(!readDeviceInput)return spaceHeld;
#if ENABLE_INPUT_SYSTEM
            if(Gamepad.current!=null&&Gamepad.current.rightTrigger.ReadValue()>.2f)return true;
#endif
            return Input.GetKey(KeyCode.E);
        }
    }
    public void SetControlInput(Vector2 move,bool held,Vector2 look)
    { moveInput=Vector2.ClampMagnitude(move,1);spaceHeld=held;triggerPressure=held?1:0;usingGamepad=false;lookInput=look; }
    void Start()
    {
        if(!field||!playerCamera||!capsule||!body){failure="Scene setup incomplete. Use Tools > Liminal Playable > Rebuild Preview Scene.";enabled=false;return;}
        if(!GetComponent<LiminalHaptics>())gameObject.AddComponent<LiminalHaptics>().source=this;
        if(!presentation)presentation=gameObject.AddComponent<LiminalFinalPresentation>();
        presentation.player=this;
        if(!chapterTwo)chapterTwo=gameObject.AddComponent<SceneTwoLivingConcrete>();
        chapterTwo.player=this;
        if(!journey)journey=gameObject.AddComponent<LiminalShowcaseJourney>();
        journey.player=this;journey.startChapter=startShowcaseChapter;
        if(!GetComponent<LiminalActionAudio>())gameObject.AddComponent<LiminalActionAudio>().player=this;
        if(!GetComponent<LiminalAmbientScore>())gameObject.AddComponent<LiminalAmbientScore>().player=this;
        field.Initialize();
        skins=body.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var filters=body.GetComponentsInChildren<MeshFilter>(true);
        pieces=new Transform[skins.Length+filters.Length];int k=0;
        foreach(var s in skins)pieces[k++]=s.transform;
        foreach(var f in filters)pieces[k++]=f.transform;
        piecePositions=new Vector3[pieces.Length];pieceRotations=new Quaternion[pieces.Length];pieceScales=new Vector3[pieces.Length];
        for(int i=0;i<pieces.Length;i++){piecePositions[i]=pieces[i].localPosition;pieceRotations[i]=pieces[i].localRotation;pieceScales[i]=pieces[i].localScale;}
        speed=4.8f;capsule.height=2.0f;capsule.center=new Vector3(0,1,0);
        Restart();
        if(startOnOtherSide)EnterSecondSidePreview();
    }
    public void Restart()
    {
        ladder=-1;
        if(!capsule)return;capsule.enabled=false;
        gravityFrame=Quaternion.identity;yaw=0;pitch=8;verticalSpeed=0;supportIndex=-1;stateTime=0;
        if(chapterTwo)chapterTwo.ResetChapter();
        if(journey)journey.ResetJourney();
        lastGrounded=-10;jumpBufferedUntil=-10;
        automaticQuake=false;QuakeStrength=0;jumpRequested=false;field.quake=0;
        if(presentation)presentation.ResetJourney();
        autoForm=false;phase=Phase.Dormant;life=mechanismProgress=0;spaceHeld=false;
        transform.rotation=Quaternion.identity;
        birthPoint.y=field.SurfaceAt(birthPoint,false)-.90f;transform.position=birthPoint;
        field.SetOpening(mechanismPoint,0);field.SetBirthOpening(birthPoint,0);
        if(weather)weather.SetOtherSide(0);
        UpdateBody();UpdateCamera(1);
    }

    bool paused, sprint, autoForm;
    float stride;
    float previousScale, nextToggle;
    bool previousAudio;
    int ladder=-1;
    float climbTime;
    Vector3 climbFrom, climbTo;
    public bool Climbing => ladder>=0;
    public bool Paused => paused;
    [UnityEngine.Scripting.Preserve]
    public void PauseFromBrowser(){
        if(phase==Phase.Dormant || !readDeviceInput || paused || !isActiveAndEnabled || Time.unscaledTime<nextToggle)return;
        previousScale=Time.timeScale; previousAudio=AudioListener.pause;
        paused=true; Time.timeScale=0; AudioListener.pause=true;
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        nextToggle=Time.unscaledTime+.2f;
    }
    void OnApplicationFocus(bool focus){if(!focus && phase!=Phase.Dormant)PauseFromBrowser();}
    void ResumePlay(){
        paused=false;Time.timeScale=previousScale;AudioListener.pause=previousAudio;
        Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;
        nextToggle=Time.unscaledTime+.25f;
    }
    public int AtLadder(){
        if(!presentation || phase!=Phase.FreeUpper)return -1;
        for(int i=0;i<3;i++){
            Vector3 d=transform.position-presentation.sites[i];
            if(d.y<1.5f && (new Vector2(d.x-1.26f,d.z-.35f)).magnitude<1.45f)return i;
            if(Mathf.Abs(d.y-(11+i*2))<.45f && new Vector2(d.x,d.z-2.7f).magnitude<2.5f)return i;
        }
        return -1;
    }
    bool TravelLadder(float dt){
        if(phase!=Phase.FreeUpper){ladder=-1;return false;}
        if(!Climbing){
            int i=AtLadder();
            if(i<0||!readDeviceInput)return false;
            bool use=Input.GetKeyDown(KeyCode.F);
#if ENABLE_INPUT_SYSTEM
            use|=Gamepad.current!=null && Gamepad.current.buttonWest.wasPressedThisFrame;
#endif
            if(!use)return false;
            ladder=i;climbTime=0;climbFrom=transform.position;
            Vector3 foot=presentation.sites[i]+new Vector3(1.26f,0,.35f);
            foot.y=field.SurfaceAt(foot,false)+.06f;
            climbTo=climbFrom.y>5?foot:presentation.sites[i]+new Vector3(.7f,11.05f+i*2,2.35f);
            supportIndex=-1;capsule.enabled=false;
        }
        climbTime=Mathf.Min(1,climbTime+dt/3.2f);
        Vector3 axis=presentation.sites[ladder]+new Vector3(1.26f,0,.35f);
        Vector3 a=axis,b=axis;a.y=climbFrom.y;b.y=climbTo.y;
        float t=climbTime;
        transform.position=t<.14f?Vector3.Lerp(climbFrom,a,Smooth(t/.14f)):
            t<.86f?Vector3.Lerp(a,b,Smooth((t-.14f)/.72f)):Vector3.Lerp(b,climbTo,Smooth((t-.86f)/.14f));
        jumpRequested=false;verticalSpeed=0;
        if(t>=1){ladder=-1;capsule.enabled=true;}
        return true;
    }
    void DrawMenu(){
        float w=Screen.width,h=Screen.height,u=Mathf.Min(w/960f,h/540f);
        var label=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.RoundToInt(15*u)};
        label.normal.textColor=new Color(.86f,1,.23f);
        GUI.depth=-100;
        if(!paused){
            if(phase==Phase.Dormant || (journey && journey.EndingComplete))return;
            label.fontSize=(int)(12*u);label.normal.textColor=Color.black;GUI.Label(new Rect(w-164*u,17*u,150*u,31*u),usingGamepad?"OPTIONS / PAUSE":"ESC / PAUSE",label);label.normal.textColor=Color.white;
            GUI.color=Color.white;GUI.Label(new Rect(w-165*u,16*u,150*u,31*u),usingGamepad?"OPTIONS / PAUSE":"ESC / PAUSE",label);
            return;
        }
        GUI.color=new Color(.035f,.045f,.06f,.94f);GUI.DrawTexture(new Rect(0,0,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
        Rect Row(float y,float height)=>new Rect(w*.5f-260*u,h*.5f+y*u,520*u,height*u);
        GUI.Label(Row(-161,32),"A   B O D Y   O F   N O   O N E",label);
        label.fontSize=(int)(54*u);label.normal.textColor=Color.white;
        GUI.Label(Row(-120,72),"PAUSED",label);
        label.fontSize=(int)(16*u);
        GUI.Label(Row(-36,38),usingGamepad?"Left stick   Move      Cross   Jump      Square   Ladder":"WASD   Move       Shift   Sprint       Space   Jump",label);
        GUI.Label(Row(2,34),usingGamepad?"R2   Interact       Options   Resume":"E   Interact       F   Ladder       Esc / P   Resume",label);
        var button=new GUIStyle(GUI.skin.button){fontSize=(int)(19*u)};
        GUI.color=new Color(.8f,1,.3f);GUI.DrawTexture(Row(72,1),Texture2D.whiteTexture);GUI.color=Color.white;button=new GUIStyle(label);button.normal.textColor=new Color(.8f,1,.3f);
        if(GUI.Button(Row(72,44),"R E S U M E",button))ResumePlay();
        if(GUI.Button(Row(116,44),"RESTART GAME",button)){
            Restart();ResumePlay();autoForm=true;phase=Phase.Forming;
        }
        if(GUI.Button(Row(160,44),"EXIT TO TITLE",button)){
            Restart();ResumePlay();
            Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        }
#if UNITY_STANDALONE && !UNITY_EDITOR
        if(GUI.Button(Row(204,44),"QUIT",button))Application.Quit();
#endif
        GUI.backgroundColor=Color.white;
    }
    void Update()
    {
        if(readDeviceInput){
            bool toggle=Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.P);
#if ENABLE_INPUT_SYSTEM
            toggle|=Gamepad.current!=null && Gamepad.current.startButton.wasPressedThisFrame;
#endif
            if(toggle && Time.unscaledTime>=nextToggle){if(paused)ResumePlay();else PauseFromBrowser();return;}
            if(paused)return;
            sprint=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
            // Legacy Horizontal/Vertical include joystick axes: never use them to choose keyboard over gamepad.
            float keyX=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
            float keyY=(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0);
            moveInput=Vector2.ClampMagnitude(new Vector2(keyX,keyY),1);
            spaceHeld=Input.GetKey(KeyCode.Space);
            jumpRequested=Input.GetKeyDown(KeyCode.Space);

            if(Input.GetMouseButtonDown(0)||Input.GetKeyDown(KeyCode.Space)){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
            lookInput=Cursor.lockState==CursorLockMode.Locked?new Vector2(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y")):Vector2.zero;
            if(Input.GetKeyDown(KeyCode.V))thirdPerson=!thirdPerson;
            if(Input.GetKeyDown(KeyCode.R))Restart();
            triggerPressure=spaceHeld?1:0;
#if ENABLE_INPUT_SYSTEM
            var pad=Gamepad.current;
            if(pad!=null)
            {
                Vector2 stick=pad.leftStick.ReadValue(), view=pad.rightStick.ReadValue();
                float pressure=pad.rightTrigger.ReadValue();
                bool active=pad.selectButton.wasPressedThisFrame||stick.sqrMagnitude>.01f||view.sqrMagnitude>.01f||pad.buttonSouth.isPressed||pressure>.05f||pad.buttonNorth.wasPressedThisFrame;
                if(active)usingGamepad=true;
                if(moveInput.sqrMagnitude>.01f||Input.GetKeyDown(KeyCode.Space)||(Mathf.Abs(Input.GetAxis("Mouse X"))+Mathf.Abs(Input.GetAxis("Mouse Y"))>.01f))usingGamepad=false;
                if(usingGamepad)
                {
                    moveInput=Vector2.ClampMagnitude(stick,1);
                    lookInput=view*(90f*Time.deltaTime);
                    jumpRequested=pad.buttonSouth.wasPressedThisFrame;
                    bool birth=phase==Phase.Dormant||phase==Phase.Forming;
                    spaceHeld=birth?pad.buttonSouth.isPressed:pressure>.08f;
                    triggerPressure=birth?(spaceHeld?1:0):Mathf.InverseLerp(.08f,.95f,pressure);
                    if(pad.buttonNorth.wasPressedThisFrame)thirdPerson=!thirdPerson;
                    if(pad.selectButton.wasPressedThisFrame)Restart();
                }
            }
            else usingGamepad=false;
#endif
        }
        float dt=Mathf.Min(Time.deltaTime,.05f);stateTime+=dt;
        field.Step(Time.time);
        if(journey&&journey.Crossing){jumpRequested=false;sprint=false;return;}
        if(weather&&(spaceHeld||moveInput.sqrMagnitude>.01f||lookInput.sqrMagnitude>.01f||jumpRequested))weather.StartAudioFromGesture();
        if(phase==Phase.Dormant||phase==Phase.Forming)
        {
            if(autoForm||spaceHeld){phase=Phase.Forming;life=Mathf.MoveTowards(life,1,dt/Mathf.Max(.1f,formationSeconds));}
            Vector3 p=birthPoint;p.y=Mathf.Lerp(field.SurfaceAt(birthPoint,false)-.90f,field.SurfaceAt(birthPoint,false)+.04f,Smooth(life));transform.position=p;
            field.SetBirthOpening(birthPoint,Mathf.Sin(life*Mathf.PI)*.25f);
            if(life>=1){autoForm=false;phase=Phase.FreeUpper;capsule.enabled=true;verticalSpeed=-1;stateTime=0;}
        }
        else if(phase==Phase.FreeUpper||phase==Phase.FreeLower||phase==Phase.FreeSecret||phase==Phase.FreeGallery||phase==Phase.FreeAftermath)
        {
            yaw+=lookInput.x*2.0f;pitch=Mathf.Clamp(pitch-lookInput.y*2,-55,65);
            transform.rotation=gravityFrame*Quaternion.Euler(0,yaw,0);
            if(!TravelLadder(dt))Move(dt);
            if((phase==Phase.FreeUpper&&transform.position.y< -8)||(phase==Phase.FreeLower&&transform.position.y>8)){phase=Phase.EdgeFalling;stateTime=0;capsule.enabled=false;}
            if(phase==Phase.FreeSecret&&transform.position.y< -35)Restart();
            if(phase==Phase.FreeUpper&&!presentation&&spaceHeld&&DistanceToMechanism()<=triggerRadius)
            {phase=Phase.Arming;capsule.enabled=false;mechanismProgress=0;stateTime=0;lastFoot=transform.position;}
        }
        else if(phase==Phase.EdgeFalling)
        {
            transform.position-=transform.up*8*dt;
            if(stateTime>2)EnterSecret();
        }
        else if(phase==Phase.Arming)
        {
            mechanismProgress=automaticQuake?Mathf.SmoothStep(0,1,Mathf.InverseLerp(.9f,3.0f,stateTime)):Mathf.MoveTowards(mechanismProgress,spaceHeld?triggerPressure:0,dt/Mathf.Max(.1f,mechanismHoldSeconds));
            QuakeStrength=automaticQuake?Mathf.Sin(Mathf.Clamp01(stateTime/3.1f)*Mathf.PI):0;field.quake=QuakeStrength;
            field.SetOpening(mechanismPoint,mechanismProgress);
            Vector3 p=Vector3.Lerp(lastFoot,new Vector3(mechanismPoint.x,lastFoot.y,mechanismPoint.z),Smooth(mechanismProgress));
            p.y=field.SurfaceAt(mechanismPoint,false)+.04f;transform.position=p;
            if(mechanismProgress>=1)BeginFall();
            else if(!automaticQuake&&!spaceHeld&&mechanismProgress<=0){phase=Phase.FreeUpper;capsule.enabled=true;verticalSpeed=-1;}
        }
        else if(phase==Phase.Falling)
        {
            float p=Mathf.Clamp01(stateTime/Mathf.Max(.1f,fallSeconds));
            transform.position=Vector3.Lerp(fallStart,fallEnd,Smooth(p));
            transform.rotation=Quaternion.Slerp(fallRotationStart,fallRotationEnd,Smooth(p));
            if(weather)weather.SetOtherSide(Mathf.SmoothStep(0,1,Mathf.InverseLerp(.35f,.66f,p)));
            field.SetOpening(mechanismPoint,p<.65f?1:Mathf.Lerp(1,0,Mathf.InverseLerp(.65f,1,p)));
            if(p>=1)
            {
                gravityFrame=fallFrameEnd;phase=Phase.Settling;stateTime=0;verticalSpeed=-1;supportIndex=-1;
                transform.position=fallEnd;transform.rotation=fallRotationEnd;
                // The opposite surface of the original collider field is now underfoot.
                field.SetOpening(mechanismPoint,0);field.Step(Time.time);
            }
        }
        else if(phase==Phase.Settling)
        {
            field.SetOpening(mechanismPoint,0);
            Vector3 p=transform.position;p.y=field.SurfaceAt(mechanismPoint,true)-.04f;transform.position=p;
            if(stateTime>=settleSeconds){phase=Phase.FreeLower;capsule.enabled=true;stateTime=0;}
        }
        UpdateBody();
    }
    public void WarpToShowcase(Vector3 point,Phase chapter)
    {
        capsule.enabled=false;gravityFrame=Quaternion.identity;transform.rotation=Quaternion.identity;yaw=0;pitch=0;transform.position=point;life=1;phase=chapter;verticalSpeed=-1;supportIndex=-1;capsule.enabled=true;UpdateBody();UpdateCamera(0);
    }
    public void EnterSecondSidePreview()
    {
        if(chapterTwo)chapterTwo.ResetChapter();
        capsule.enabled=false;gravityFrame=Quaternion.Euler(180,0,0);transform.rotation=gravityFrame;yaw=0;pitch=0;
        Vector3 point=new Vector3(0,0,34);point.y=field.SurfaceAt(point,true)-.04f;transform.position=point;
        life=1;phase=Phase.FreeLower;verticalSpeed=-1;supportIndex=-1;weather.SetOtherSide(1);capsule.enabled=true;UpdateBody();UpdateCamera(0);
    }
    void EnterSecret()
    {
        if(!transform.parent.Find("The_forgotten_platform"))
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name="The_forgotten_platform";g.transform.SetParent(transform.parent,false);g.transform.position=new Vector3(0,-24,0);g.transform.localScale=new Vector3(24,1,24);g.GetComponent<Renderer>().sharedMaterial=field.concrete;
            for(int i=0;i<5;i++){var stone=GameObject.CreatePrimitive(PrimitiveType.Cube);stone.name="Forgotten_fragment_"+i;stone.transform.SetParent(g.transform.parent,false);stone.transform.position=new Vector3(-6+i*3,-22.5f,7);stone.transform.localScale=new Vector3(.7f,2,.7f);stone.GetComponent<Renderer>().sharedMaterial=field.concrete;}
        }
        capsule.enabled=false;gravityFrame=Quaternion.identity;transform.rotation=Quaternion.identity;yaw=0;pitch=0;transform.position=new Vector3(0,-23.46f,-5);verticalSpeed=-1;supportIndex=-1;phase=Phase.FreeSecret;capsule.enabled=true;
    }
    public void BeginEarthquake()
    {
        if(phase!=Phase.FreeUpper)return;
        mechanismPoint=field.NearestGap(transform.position);automaticQuake=true;
        phase=Phase.Arming;capsule.enabled=false;mechanismProgress=0;stateTime=0;lastFoot=transform.position;
        if(weather)weather.PlayGroundRumble();
    }
    public void RequestJump(){jumpRequested=true;}
    void BeginFall()
    {
        QuakeStrength=0;field.quake=0;
        phase=Phase.Falling;stateTime=0;capsule.enabled=false;
        fallStart=transform.position;
        fallEnd=new Vector3(mechanismPoint.x,field.SurfaceAt(mechanismPoint,true)-.04f,mechanismPoint.z);
        fallRotationStart=transform.rotation;
        Quaternion flip=Quaternion.AngleAxis(180,transform.right);
        fallRotationEnd=flip*fallRotationStart;fallFrameEnd=flip*gravityFrame;
        eyeStart=mechanismPoint+Vector3.up*(fallStart.y+eyeHeight);
        eyeEnd=fallEnd+Vector3.down*eyeHeight;
        eyeRotationStart=fallRotationStart;
        pitch=0;
    }
    void Move(float dt)
    {
        Vector3 up=transform.up;
        if(supportIndex>=0)capsule.Move(Vector3.up*field.HeightDelta(supportIndex));
        bool grounded=false;int index=-1;
        Vector3[] offsets={Vector3.zero,transform.right*.23f,-transform.right*.23f,transform.forward*.23f,-transform.forward*.23f,(transform.right+transform.forward)*.23f,(transform.right-transform.forward)*.23f,(-transform.right+transform.forward)*.23f,(-transform.right-transform.forward)*.23f};
        foreach(var off in offsets)
        {
            if(Physics.Raycast(transform.position+up*.14f+off,-up,out RaycastHit h,.43f,1,QueryTriggerInteraction.Ignore))
            {grounded=true;var tile=h.collider.GetComponent<LiminalTileCollider>();if(tile)index=tile.index;break;}
        }
        supportIndex=index;
        if(grounded&&verticalSpeed<=0)verticalSpeed=-1;
        else verticalSpeed=Mathf.Max(-12,verticalSpeed-13*dt);
        if(grounded&&verticalSpeed<=0)lastGrounded=Time.time;
        if(jumpRequested)jumpBufferedUntil=Time.time+.14f;
        if(jumpBufferedUntil>=Time.time&&Time.time-lastGrounded<.12f){verticalSpeed=Mathf.Sqrt(26*jumpHeight);supportIndex=-1;jumpBufferedUntil=-10;lastGrounded=-10;}
        jumpRequested=false;
        Vector3 direction=transform.right*moveInput.x+transform.forward*moveInput.y;
        stride=Mathf.MoveTowards(stride,sprint && direction.sqrMagnitude>.01f?1:0,dt*6);
        capsule.Move((direction*speed*(1+stride*1.2f)+up*verticalSpeed)*dt);
        // No invisible X/Z clamp: the physical slab edge is walkable and can be crossed.
    }
    void UpdateBody()
    {
        if(!body)return;
        float s=Smooth(life);
        body.localScale=new Vector3(1,Mathf.Lerp(.07f,1,s),1);
        body.localPosition=new Vector3(0,-.10f,0);
        foreach(var renderer in skins)
            if(renderer.sharedMesh)for(int i=0;i<renderer.sharedMesh.blendShapeCount;i++)renderer.SetBlendShapeWeight(i,s*100);
        float motion=Mathf.InverseLerp(.4f,1,life);
        for(int i=0;i<pieces.Length;i++)
        {
            pieces[i].localPosition=piecePositions[i]+Vector3.up*(Mathf.Sin(Time.time*1.7f+i*1.4f)*.013f*motion);
            pieces[i].localRotation=pieceRotations[i]*Quaternion.Euler(Mathf.Sin(Time.time*1.3f+i)*1.4f*motion,0,Mathf.Cos(Time.time*1.6f+i)*1.7f*motion);
            pieces[i].localScale=pieceScales[i]*(1+Mathf.Sin(Time.time*1.7f+i)*.012f*motion);
        }
    }
    void LateUpdate()
    {
        if(paused)return;
        if(playerCamera&&field){
            UpdateCamera(Time.deltaTime);
            playerCamera.fieldOfView=Mathf.Lerp(playerCamera.fieldOfView,65+(sprint&&!Climbing&&moveInput.sqrMagnitude>.01f?stride*8:0),1-Mathf.Exp(-9*Time.deltaTime));
        }
        if(field&&phase!=Phase.FreeLower&&phase!=Phase.Settling)
        {
            var seam=transform.parent.Find("MECHANISM__crossing_at_Z4");
            var line=seam?seam.GetComponent<LineRenderer>():null;
            if(line){float y=field.SurfaceAt(mechanismPoint,false)+.18f;line.startWidth=line.endWidth=.07f;
                line.SetPositions(new[]{new Vector3(mechanismPoint.x-1.5f,y,mechanismPoint.z),new Vector3(mechanismPoint.x,y,mechanismPoint.z),new Vector3(mechanismPoint.x,y,mechanismPoint.z+1.5f)});}
        }
    }
    void UpdateCamera(float dt)
    {
        Vector3 up=transform.up,look=transform.position+up*.70f;
        Vector3 pos=thirdPerson?transform.TransformPoint(new Vector3(2.1f,1.9f,-3.6f)):transform.TransformPoint(new Vector3(0,eyeHeight,0));
        Quaternion rot=thirdPerson?Quaternion.LookRotation(look-pos,up):transform.rotation*Quaternion.Euler(pitch,0,0);
        if(thirdPerson&&(phase==Phase.FreeUpper||phase==Phase.FreeLower)&&Physics.SphereCast(look,.12f,(pos-look).normalized,out RaycastHit h,Vector3.Distance(look,pos),1,QueryTriggerInteraction.Ignore))pos=look+(pos-look).normalized*Mathf.Max(.4f,h.distance-.08f);
        if(phase==Phase.Arming)
        {
            float s=Smooth(mechanismProgress);
            pos=Vector3.Lerp(pos,new Vector3(mechanismPoint.x,transform.position.y+eyeHeight,mechanismPoint.z),s);
            rot=Quaternion.Slerp(rot,transform.rotation,s);
        }
        else if(phase==Phase.Falling)
        {
            float s=Smooth(Mathf.Clamp01(stateTime/Mathf.Max(.1f,fallSeconds)));
            pos=Vector3.Lerp(eyeStart,eyeEnd,s);
            rot=Quaternion.Slerp(eyeRotationStart,Quaternion.AngleAxis(180,fallRotationStart*Vector3.right)*eyeRotationStart,s);
        }
        else if(phase==Phase.Settling)
        {
            float s=Smooth(Mathf.Clamp01(stateTime/Mathf.Max(.1f,settleSeconds)));
            pos=Vector3.Lerp(eyeEnd,pos,s);rot=Quaternion.Slerp(fallRotationEnd,rot,s);
        }
        playerCamera.cullingMask=thirdPerson?~0:~(1<<2);
        pos+=transform.right*(Mathf.Sin(Time.time*17)*.025f*QuakeStrength)+up*(Mathf.Sin(Time.time*23)*.018f*QuakeStrength);
        rot*=Quaternion.Euler(0,0,Mathf.Sin(Time.time*11)*.65f*QuakeStrength);
        if(journey&&journey.Crossing)journey.CarryCamera(ref pos,ref rot);
        playerCamera.transform.SetPositionAndRotation(pos,rot);
    }
    public float DistanceToMechanism(){Vector3 d=transform.position-mechanismPoint;d.y=0;return d.magnitude;}
    static float Smooth(float p){p=Mathf.Clamp01(p);return p*p*(3-2*p);}
    void OnDisable(){if(paused)ResumePlay();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
    void OnGUI()
    {
        if(journey&&journey.Crossing){journey.DrawCrossing();DrawMenu();return;}
        if(presentation){if(!paused)presentation.Draw(usingGamepad);DrawMenu();return;}
        if(textStyle==null){textStyle=new GUIStyle(GUI.skin.label){fontSize=18,alignment=TextAnchor.MiddleCenter};textStyle.normal.textColor=new Color(.85f,.86f,.80f);smallStyle=new GUIStyle(textStyle){fontSize=12};}
        string title="",hint="";
        switch(phase)
        {
            case Phase.Dormant:case Phase.Forming:title="HOLD SPACE — BECOME A BODY";hint="Release to pause. Your progress stays.";break;
            case Phase.FreeUpper:title=DistanceToMechanism()<=triggerRadius?"HOLD SPACE — PASS THROUGH":"FOLLOW THE MOVING SEAM";hint="WASD / arrows move · Hold right mouse to look · V change view · R restart";break;
            case Phase.Arming:title="HOLD SPACE — LET THE FLOOR OPEN";hint="Release to cancel.";break;
            case Phase.Falling:title="";break;
            case Phase.Settling:title="";break;
            case Phase.FreeLower:title="THE SAME FLOOR. THE OTHER SIDE.";hint="You can move again. WASD · Right mouse look · V view · R restart";break;
        }
        if(phase==Phase.FreeUpper&&playerCamera)
        {
            float distance=DistanceToMechanism();
            Vector3 target=mechanismPoint;target.y=field.SurfaceAt(target,false)+.45f;
            Vector3 screen=playerCamera.WorldToScreenPoint(target);
            string marker="[ CRACK " + distance.ToString("0.0") + " m ]";
            if(screen.z<=0){screen.x=Screen.width*.5f;screen.y=Screen.height*.72f;marker="TURN AROUND - " + marker;}
            float x=Mathf.Clamp(screen.x,130,Mathf.Max(130,Screen.width-130));
            float y=Mathf.Clamp(Screen.height-screen.y,40,Mathf.Max(40,Screen.height-125));
            GUI.Box(new Rect(x-130,y-18,260,36),GUIContent.none);
            GUI.Label(new Rect(x-130,y-18,260,36),marker,textStyle);
            title=distance<=triggerRadius?"HOLD SPACE — OPEN THE CRACK":"WALK TOWARDS THE CRACK MARKER";
        }
        if(usingGamepad)
        {
            if(phase==Phase.Dormant||phase==Phase.Forming)title="HOLD X — BECOME A BODY";
            else if(phase==Phase.FreeUpper)title=DistanceToMechanism()<=triggerRadius?"SQUEEZE R2 — OPEN THE CRACK":"FOLLOW THE CRACK MARKER";
            else if(phase==Phase.Arming)title="SQUEEZE R2 FULLY — LET GO TO CANCEL";
            hint="Left stick: move · Right stick: look · Triangle: view · Create: restart";
        }
        if(!string.IsNullOrEmpty(failure))title=failure;
        GUI.Label(new Rect(0,Screen.height-83,Screen.width,30),title,textStyle);GUI.Label(new Rect(0,Screen.height-52,Screen.width,25),hint,smallStyle);
        float progress=(phase==Phase.Dormant||phase==Phase.Forming)?life:phase==Phase.Arming?mechanismProgress:-1;
        if(progress>=0){Color old=GUI.color;GUI.color=new Color(.55f,.66f,.57f,.8f);GUI.DrawTexture(new Rect(Screen.width*.4f,Screen.height-21,Screen.width*.2f*progress,2),Texture2D.whiteTexture);GUI.color=old;}
    }
}

