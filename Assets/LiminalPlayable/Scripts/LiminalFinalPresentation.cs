using UnityEngine;

// Scene-specific exploration and restrained presentation. Does not alter other scenes.
public sealed class LiminalFinalPresentation : MonoBehaviour
{
    public LiminalMechanismController player;
    public float observationSeconds=1.2f;
    public Vector3[] sites={new Vector3(4,0,6),new Vector3(-12,0,12),new Vector3(16,0,20)};
    public bool ExplorationComplete {get;private set;}
    public int ObservedCount {get;private set;}
    float[] observed=new float[3];bool initialized;
    Material upperMaterial,whiteMaterial,rust,steel;bool lowerStyle;
    LineRenderer seam;Material ink;GUIStyle caption,small;
    readonly Transform[] plungers=new Transform[3];
    public float PressureFeedback=>player.phase==LiminalMechanismController.Phase.FreeUpper&&ObservedCount<3?.33f*observed[ObservedCount]/Mathf.Max(.1f,observationSeconds):0;
    Mesh works;
    Material signal,cover;
    RenderTexture poster;
    bool armed;
    float endSince=-1;
    GUIStyle type;
    void Letter(float x,float y,float width,int size,string value,Color color,bool bold=false){
        if(type==null)type=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleLeft,padding=new RectOffset(),clipping=TextClipping.Clip};
        type.fontSize=size;type.normal.textColor=color;type.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        GUI.Label(new Rect(x,y,width,size*1.45f),value,type);
    }
    void Rule(float x,float y,float w,float h,Color c){
        var old=GUI.color;GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=old;
    }
    void Cover(bool end,bool pad){
        float w=Screen.width,h=Screen.height,unit=Mathf.Min(w/1.55f,h);
        var cream=new Color(.96f,.935f,.84f);var lime=new Color(.77f,1,.16f);
        if(Event.current.type==EventType.Repaint){
            int width=Mathf.Min(1920,Screen.width),height=Mathf.Max(1,Mathf.RoundToInt(width*h/w));
            if(!poster||poster.width!=width||poster.height!=height){
                if(poster){poster.Release();Destroy(poster);}
                poster=new RenderTexture(width,height,0);
            }
            cover.SetFloat("_Aspect",w/h);cover.SetFloat("_Ending",end?1:0);cover.SetFloat("_First",end&&player.journey.CoralFirst?1:0);
            var prior=RenderTexture.active;
            Graphics.Blit(Texture2D.whiteTexture,poster,cover);
            RenderTexture.active=prior;
            GUI.DrawTexture(new Rect(0,0,w,h),poster);
        }
        float x=w*.068f;
        int micro=Mathf.Max(12,(int)(unit*.021f)),big=(int)(unit*.09f);
        Rule(x,h*.225f,unit*.055f,2,lime);
        Letter(x,h*.25f,w*.5f,micro,end?"IV     /     COMMON GROUND":"I     /     DISTILLATION",cream);
        Letter(x,h*.338f,w*.52f,big,"A BODY",cream);
        Letter(x,h*.338f+big*1.01f,w*.52f,big,end?"OF US":"OF NO ONE",cream);
        Letter(x,h*.64f,w*.55f,micro,end?(player.journey.CoralFirst?"You carried a stranger’s voice home.":"You left a path for someone else."):"You were cast in concrete. Others are still inside.",cream);
        Letter(x,h*.83f,w*.65f,micro,end?"[ R ]   Begin again        [ 4 ]   Replay the last movement":"[ SPACE ]   Hold to take form",lime,true);
    }
    public static void Mark(LiminalMechanismController c,Vector3 point,Color color){
        if(Event.current==null||Event.current.type!=EventType.Repaint)return;
        var camera=c.playerCamera;
        Vector3 v=camera.WorldToViewportPoint(point);
        float dx=v.x-.5f,dy=.5f-v.y;
        if(v.z<0){dx=-dx;dy=0;}
        bool edge=v.z<0||Mathf.Abs(dx)>.45f||Mathf.Abs(dy)>.32f;
        if(v.z<0)dx=dx<0?-.45f:.45f;
        float px=Screen.width*(.5f+Mathf.Clamp(dx,-.45f,.45f)),py=Screen.height*(.5f+Mathf.Clamp(dy,-.32f,.32f));
        float r=Mathf.Clamp(Screen.height*.009f,6,16);
        var m=GUI.matrix;var old=GUI.color;
        GUIUtility.RotateAroundPivot(45,new Vector2(px,py));
        for(int i=0;i<3;i++){
            GUI.color=i==1?color:new Color(.02f,.024f,.026f,.94f);
            float a=r*(1-i*.29f);
            GUI.DrawTexture(new Rect(px-a,py-a,a*2,a*2),Texture2D.whiteTexture);
        }
        GUI.matrix=m;GUI.color=old;
    }
    void Context(string message){
        float size=Mathf.Clamp(Screen.height/56f,13,26);
        float w=Mathf.Min(Screen.width*.95f,message.Length*size*.54f+size*2);
        Rule(Screen.width*.025f,Screen.height*.045f,w,size*2.35f,new Color(.02f,.025f,.032f,.87f));
        Rule(Screen.width*.025f,Screen.height*.045f,3,size*2.35f,new Color(.78f,1,.12f));
        Letter(Screen.width*.025f+size,Screen.height*.045f+.43f*size,w-size,(int)size,message,Color.white);
    }
    public static string Guide(LiminalMechanismController c,Vector3 target){
        Mark(c,target+c.transform.up*1.55f,new Color(.84f,1,.15f));
        Vector3 d=target-c.transform.position;d.y=0;
        Vector3 up=c.transform.up;
        float angle=Vector3.SignedAngle(Vector3.ProjectOnPlane(c.playerCamera.transform.forward,up),d,up);
        return (Mathf.Abs(angle)>140?"turn around":Mathf.Abs(angle)<19?"ahead":angle<0?"left":"right")+"     "+Mathf.CeilToInt(d.magnitude)+" m";
    }
    void Pressure(){
        for(int j=0;j<3;j++){
            float f=Mathf.Clamp01(observed[j]/observationSeconds);
            plungers[j].localPosition=Vector3.up*(-2.5f+f*1.85f);
            plungers[j].GetComponent<Renderer>().sharedMaterial=j<ObservedCount?steel:j==ObservedCount?signal:rust;
        }
        int i=ObservedCount;if(i>=3)return;
        Vector3 d=transform.position-sites[i];d.y=0;
        if(d.magnitude<4.4f){
            if(player.Responding)observed[i]=Mathf.Min(observationSeconds,observed[i]+Time.deltaTime);
            if(observed[i]>=observationSeconds)armed=true;
            if(armed&&!player.Responding){
                armed=false;ObservedCount++;player.weather.PlayPressureRelease(sites[i]+Vector3.up*2);
            }
        }else{observed[i]=0;armed=false;}
        player.field.quake=.16f*observed[i]/observationSeconds;
    }

    public void ResetJourney(){endSince=-1;armed=false;ExplorationComplete=false;ObservedCount=0;for(int i=0;i<observed.Length;i++)observed[i]=0;}
    void Start()
    {
        if(!player)player=GetComponent<LiminalMechanismController>();
        player.thirdPerson=false;
        // Bounding boxes around hollow architecture used to block its visible openings.
        foreach(var mf in player.field.environment.GetComponentsInChildren<MeshFilter>())
        {
            if(mf.name.StartsWith("Slab_")||!mf.sharedMesh)continue;
            foreach(var box in mf.GetComponents<BoxCollider>()){box.enabled=false;Destroy(box);}
            var mesh=mf.GetComponent<MeshCollider>();if(!mesh)mesh=mf.gameObject.AddComponent<MeshCollider>();mesh.sharedMesh=mf.sharedMesh;
        }
        var marker=transform.parent.Find("MECHANISM__crossing_at_Z4");if(marker){seam=marker.GetComponent<LineRenderer>();if(seam)seam.enabled=false;}
        player.weather.lightningEnabled=false;
        var template=Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"M_Illustrated");
        Shader shader=template?template.shader:null;
        if(shader)
        {
            foreach(string name in new[]{"M_Concrete","M_Concrete_Cold"})
            {
                var original=Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+name);if(!original)continue;
                var mat=new Material(original);mat.shader=shader;mat.enableInstancing=true;
                foreach(var r in transform.parent.GetComponentsInChildren<Renderer>())if(r.sharedMaterial==original)r.sharedMaterial=mat;
                if(player.field.concrete==original)player.field.concrete=mat;
                if(name=="M_Concrete"){ink=mat;upperMaterial=mat;mat.SetFloat("_Industrial",1);mat.SetColor("_BaseColor",new Color(.55f,.56f,.50f));}
                else {mat.SetFloat("_Industrial",0);mat.SetColor("_BaseColor",new Color(.86f,.88f,.83f));whiteMaterial=mat;}
            }
        }
        if(player.weather.upperLight)player.weather.upperLight.shadows=LightShadows.None;
        if(player.weather.lowerLight)player.weather.lowerLight.shadows=LightShadows.None;
        // Vast incomplete silhouettes, interrupted by fog rather than detailed factory props.
        Vector3[] masses={new Vector3(-38,38,74),new Vector3(29,51,110),new Vector3(1,74,156)};
        Vector3[] sizes={new Vector3(17,76,29),new Vector3(12,102,48),new Vector3(64,14,18)};
        for(int i=0;i<masses.Length;i++)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name="Indeterminate_megastructure_"+i;g.transform.SetParent(transform.parent,false);g.transform.position=masses[i];g.transform.localScale=sizes[i];g.GetComponent<Renderer>().sharedMaterial=ink?ink:player.field.concrete;
        }
        var press=Resources.Load<Shader>(LiminalPlayableBootstrap.ResourceRoot+"OffsetPress");
        cover=new Material(Resources.Load<Shader>(LiminalPlayableBootstrap.ResourceRoot+"Palimpsest"));
        upperMaterial.shader=press;upperMaterial.SetColor("_Ink",new Color(.48f,.46f,.43f));
        whiteMaterial.shader=press;whiteMaterial.SetColor("_Ink",new Color(.91f,.94f,1));whiteMaterial.SetFloat("_Paper",1);
        rust=new Material(upperMaterial);rust.SetColor("_Ink",new Color(.56f,.32f,.23f));
        steel=new Material(upperMaterial);steel.SetColor("_Ink",new Color(.18f,.2f,.22f));
        signal=new Material(upperMaterial);signal.SetColor("_Ink",new Color(1,.96f,.68f));
        var plant=new WorksGeometry();plant.Factory(sites);
        works=plant.Finish(transform.parent,"01   DISTILLATION",new[]{steel,upperMaterial,rust,signal});
        for(int j=0;j<3;j++){
            Vector3 hub=sites[j]+Vector3.forward*2.7f;
            var housing=new GameObject("Pressure housing "+j);housing.transform.SetParent(transform.parent,false);housing.transform.position=hub+Vector3.up*4.7f;
            var col=housing.AddComponent<CapsuleCollider>();col.radius=1.74f;col.height=9.2f;
            var ring=GameObject.CreatePrimitive(PrimitiveType.Cylinder);ring.name="Compression ring";ring.transform.SetParent(housing.transform,false);
            ring.GetComponent<Collider>().enabled=false;ring.transform.localScale=new Vector3(3.86f,.15f,3.86f);
            plungers[j]=ring.transform;
            var deck=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            deck.name="Tank service deck";deck.transform.SetParent(housing.transform,false);
            deck.transform.position=hub+Vector3.up*(10.9f+j*2);
            deck.transform.localScale=new Vector3(4.6f,.1f,4.6f);
            deck.GetComponent<Collider>().enabled=false;
            deck.AddComponent<MeshCollider>().sharedMesh=deck.GetComponent<MeshFilter>().sharedMesh;
            deck.GetComponent<Renderer>().sharedMaterial=steel;
        }
        initialized=true;
    }
    void Update()
    {
        if(!initialized||player.Paused)return;
        bool lower=player.weather.otherSide>.5f;
        if(lower!=lowerStyle){lowerStyle=lower;player.field.SetMaterial(lower?whiteMaterial:upperMaterial);}
        if(player.phase==LiminalMechanismController.Phase.FreeUpper)
        {
            if(player.Climbing||transform.position.y>1.6f){armed=false;player.field.quake=0;return;}
            Pressure();
            ExplorationComplete=ObservedCount==3;
            if(ExplorationComplete)player.BeginEarthquake();
        }
        if(seam)seam.enabled=false; // Opening of actual slabs replaces the floating L-shaped sign.
    }
    public void Draw(bool pad)
    {
        if(caption==null){caption=new GUIStyle(GUI.skin.label){fontSize=17,alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Normal};caption.normal.textColor=new Color(.83f,.83f,.76f,.9f);small=new GUIStyle(caption){fontSize=11};}
        var p=player.phase;
        if(!cover)return;
        if(p==LiminalMechanismController.Phase.Dormant){Cover(false,pad);return;}
        if(p==LiminalMechanismController.Phase.FreeAftermath&&player.journey.EndingComplete){
            if(endSince<0)endSince=Time.time;
            if(Time.time-endSince>3){Cover(true,pad);return;}
        }else endSince=-1;
        if(p==LiminalMechanismController.Phase.FreeUpper)Context("I    Someone is knocking under the floor.");
        if(p==LiminalMechanismController.Phase.FreeLower)Context("II    The knocking came from here. Wake the three voices.");
        if(p==LiminalMechanismController.Phase.FreeGallery)Context("III    The archive kept their numbers. What did it leave out?");
        if(p==LiminalMechanismController.Phase.FreeAftermath&&player.journey.ShowObjective)Context("IV    Both need a thread. Who will you reach first?");
        string text="",help="";
        if(p==LiminalMechanismController.Phase.Dormant||p==LiminalMechanismController.Phase.Forming){text="become";help=pad?"hold CROSS":"hold space";}
        else if(p==LiminalMechanismController.Phase.FreeUpper)
        {
            if(player.Climbing){text="Service ladder";help="Look around";}
            else if(player.AtLadder()>=0 && transform.position.y>5){text="Tank roof";help=pad?"Square / climb down":"F / climb down";}
            else if(ObservedCount<3){
                var dest=sites[ObservedCount];Vector3 delta=transform.position-dest;delta.y=0;
                text=delta.magnitude<4.4f?"Let the air out   /   tank 0"+(ObservedCount+1):"Follow the yellow ring to tank 0"+(ObservedCount+1)+"     /     03";
                help=delta.magnitude<4.4f?(armed?"release now":(pad?"hold R2":"Hold E to 100%, release")+"    "+Mathf.RoundToInt(100*observed[ObservedCount]/observationSeconds)+"%"):(pad?"left stick / move     right stick / look     ":"Shift to run     ")+Guide(player,dest);
                if(transform.position.y>1.6f)help="Return to ground level";
                else if(player.AtLadder()>=0)help+=pad?"    Square / climb":"    F / climb";
            }
        }
        else if(p==LiminalMechanismController.Phase.Arming){text="All three vents are open.";help="The floor is giving way.";}
        if(p==LiminalMechanismController.Phase.FreeLower&&player.chapterTwo)text=player.chapterTwo.Caption(pad,out help);
        if((p==LiminalMechanismController.Phase.FreeGallery||p==LiminalMechanismController.Phase.FreeAftermath)&&player.journey)text=player.journey.Caption(pad,out help);
        if(p==LiminalMechanismController.Phase.FreeSecret)text="you found what the ground forgot";
        if(text.Length>0){
            var saved=GUI.color;
            int size=Mathf.Clamp(Screen.height/44,16,44);
            float h=size*4.1f,y=Screen.height-h-size*.75f;
            GUI.color=new Color(.025f,.027f,.046f,.79f);
            GUI.DrawTexture(new Rect(Screen.width*.5f-Mathf.Min(Screen.width*.49f,size*18),y,Mathf.Min(Screen.width*.98f,size*36),h),Texture2D.whiteTexture);GUI.color=saved;
            int prior=caption.fontSize;caption.fontSize=size;
            GUI.Label(new Rect(0,y+size*.45f,Screen.width,size*1.5f),text,caption);
            caption.fontSize=size*4/5;
            GUI.Label(new Rect(0,y+size*2.1f,Screen.width,size*1.45f),(player.journey&&player.journey.EndingComplete?"END     /     ":"")+help,caption);
            caption.fontSize=prior;
            float progress=p==LiminalMechanismController.Phase.Forming?player.life:p==LiminalMechanismController.Phase.FreeUpper?PressureFeedback/.33f:0;
            if(progress>0)Rule(Screen.width*.25f,y+h,Screen.width*.5f*progress,2,new Color(.77f,1,.16f));
            return;
        }
        GUI.Label(new Rect(0,Screen.height-108,Screen.width,30),text,caption);
        GUI.Label(new Rect(0,Screen.height-77,Screen.width,24),help,small);
        float v=(p==LiminalMechanismController.Phase.Dormant||p==LiminalMechanismController.Phase.Forming)?player.life:p==LiminalMechanismController.Phase.Arming?player.mechanismProgress:-1;
        if(v>=0){Color old=GUI.color;GUI.color=new Color(.72f,.72f,.64f,.55f);GUI.DrawTexture(new Rect(Screen.width*.5f-44,Screen.height-43,88*v,1),Texture2D.whiteTexture);GUI.color=old;}
    }
    void OnDestroy(){if(poster){poster.Release();Destroy(poster);}if(signal)Destroy(signal);if(cover)Destroy(cover);if(works)Destroy(works);if(ink)Destroy(ink);if(whiteMaterial)Destroy(whiteMaterial);if(rust)Destroy(rust);if(steel)Destroy(steel);}
}

