using UnityEngine;

// Scene-specific exploration and restrained presentation. Does not alter other scenes.
public sealed class LiminalFinalPresentation : MonoBehaviour
{
    public LiminalMechanismController player;
    public float observationSeconds=2.5f,minimumExploreSeconds=30;
    public Vector3[] sites={new Vector3(-14,0,0),new Vector3(12,0,15),new Vector3(-5,0,26)};
    public bool ExplorationComplete {get;private set;}
    public int ObservedCount {get;private set;}
    Vector3 previousFoot;float exploredDistance;bool positionReady;
    float[] observed=new float[3];float exploreTime,formedAt=-1;bool initialized;
    LineRenderer seam;Material ink;GUIStyle caption,small;
    public void ResetJourney(){ExplorationComplete=false;ObservedCount=0;exploredDistance=0;positionReady=false;exploreTime=0;formedAt=-1;for(int i=0;i<observed.Length;i++)observed[i]=0;}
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
                if(name=="M_Concrete")ink=mat;
            }
        }
        if(player.weather.upperLight)player.weather.upperLight.shadows=LightShadows.None;
        if(player.weather.lowerLight)player.weather.lowerLight.shadows=LightShadows.None;
        for(int i=0;i<sites.Length;i++)
        {
            for(int j=0;j<3;j++)
            {
                var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name="Listening_concrete_"+i+"_"+j;g.transform.SetParent(transform.parent,false);
                float height=2.8f+j*1.7f;g.transform.position=sites[i]+new Vector3(j*1.8f-1.8f,height*.5f,0);g.transform.localScale=new Vector3(.65f,height,2.4f);
                g.GetComponent<Renderer>().sharedMaterial=ink?ink:player.field.concrete;
            }
        }
        // Vast incomplete silhouettes, interrupted by fog rather than detailed factory props.
        Vector3[] masses={new Vector3(-38,38,74),new Vector3(29,51,110),new Vector3(1,74,156)};
        Vector3[] sizes={new Vector3(17,76,29),new Vector3(12,102,48),new Vector3(64,14,18)};
        for(int i=0;i<masses.Length;i++)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name="Indeterminate_megastructure_"+i;g.transform.SetParent(transform.parent,false);g.transform.position=masses[i];g.transform.localScale=sizes[i];g.GetComponent<Renderer>().sharedMaterial=ink?ink:player.field.concrete;
        }
        initialized=true;
    }
    void Update()
    {
        if(!initialized)return;
        if(player.phase==LiminalMechanismController.Phase.FreeUpper)
        {
            if(formedAt<0)formedAt=Time.time;
            exploreTime+=Time.deltaTime;ObservedCount=0;
            if(positionReady){Vector3 delta=player.transform.position-previousFoot;delta.y=0;exploredDistance+=Mathf.Min(delta.magnitude,.5f);}
            previousFoot=player.transform.position;positionReady=true;
            for(int i=0;i<sites.Length;i++)
            {
                Vector3 d=player.transform.position-sites[i];d.y=0;
                if(d.magnitude<5.5f)observed[i]=Mathf.Min(observationSeconds,observed[i]+Time.deltaTime);
                if(observed[i]>=observationSeconds)ObservedCount++;
            }
            ExplorationComplete=exploreTime>=minimumExploreSeconds&&(exploredDistance>=45||ObservedCount>=2);
            if(ExplorationComplete)player.BeginEarthquake();
        }
        if(seam)seam.enabled=false; // Opening of actual slabs replaces the floating L-shaped sign.
    }
    public void Draw(bool pad)
    {
        if(caption==null){caption=new GUIStyle(GUI.skin.label){fontSize=17,alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Normal};caption.normal.textColor=new Color(.83f,.83f,.76f,.9f);small=new GUIStyle(caption){fontSize=11};}
        var p=player.phase;string text="",help="";
        if(p==LiminalMechanismController.Phase.Dormant||p==LiminalMechanismController.Phase.Forming){text="become";help=pad?"hold ×":"hold space";}
        else if(p==LiminalMechanismController.Phase.FreeUpper)
        {
            if(Time.time-formedAt<7){text="the ground remembers";help=pad?"left stick / move     × / jump     right stick / look":"W A S D / move     space / jump     mouse / look     esc / release";}
            else if(!ExplorationComplete){text="";for(int i=0;i<sites.Length;i++){Vector3 d=player.transform.position-sites[i];d.y=0;if(d.magnitude<5.5f&&observed[i]<observationSeconds)text="";}}
            else if(player.DistanceToMechanism()<player.triggerRadius){text="let go of this side";help=pad?"squeeze R2":"hold space";}
            else text="something beneath you has shifted";
        }
        else if(p==LiminalMechanismController.Phase.Arming){text="";help="";}
        if(p==LiminalMechanismController.Phase.FreeLower&&player.chapterTwo)text=player.chapterTwo.Caption(pad,out help);
        if(p==LiminalMechanismController.Phase.FreeSecret)text="you found what the ground forgot";
        GUI.Label(new Rect(0,Screen.height-108,Screen.width,30),text,caption);
        GUI.Label(new Rect(0,Screen.height-77,Screen.width,24),help,small);
        float v=(p==LiminalMechanismController.Phase.Dormant||p==LiminalMechanismController.Phase.Forming)?player.life:p==LiminalMechanismController.Phase.Arming?player.mechanismProgress:-1;
        if(v>=0){Color old=GUI.color;GUI.color=new Color(.72f,.72f,.64f,.55f);GUI.DrawTexture(new Rect(Screen.width*.5f-44,Screen.height-43,88*v,1),Texture2D.whiteTexture);GUI.color=old;}
    }
    void OnDestroy(){if(ink)Destroy(ink);}
}
