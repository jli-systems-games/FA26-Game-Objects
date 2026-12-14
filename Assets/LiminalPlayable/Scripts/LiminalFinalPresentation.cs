using UnityEngine;

// Scene-specific exploration and restrained presentation. Does not alter other scenes.
public sealed class LiminalFinalPresentation : MonoBehaviour
{
    public LiminalMechanismController player;
    public float observationSeconds=1.2f,minimumExploreSeconds=10;
    public Vector3[] sites={new Vector3(4,0,6),new Vector3(-12,0,12),new Vector3(16,0,20)};
    public bool ExplorationComplete {get;private set;}
    public int ObservedCount {get;private set;}
    Vector3 previousFoot;float exploredDistance;bool positionReady;
    float[] observed=new float[3];float exploreTime,formedAt=-1;bool initialized;
    Material upperMaterial,whiteMaterial,rust,steel;bool lowerStyle,cuePlayed;
    LineRenderer seam;Material ink;GUIStyle caption,small;
    public void ResetJourney(){ExplorationComplete=false;ObservedCount=0;cuePlayed=false;exploredDistance=0;positionReady=false;exploreTime=0;formedAt=-1;for(int i=0;i<observed.Length;i++)observed[i]=0;}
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
        rust=new Material(upperMaterial);rust.SetColor("_BaseColor",new Color(.46f,.28f,.17f));
        steel=new Material(upperMaterial);steel.SetColor("_BaseColor",new Color(.23f,.26f,.24f));
        // Exposed pressure equipment, ducts and a broken gantry establish an outdoor industrial yard.
        for(int i=0;i<3;i++)
        {
            Vector3 center=sites[i];
            for(int j=0;j<3;j++)
            {
                var pipe=GameObject.CreatePrimitive(PrimitiveType.Cylinder);pipe.name="Weathered_pressure_pipe";pipe.transform.SetParent(transform.parent,false);pipe.transform.position=center+new Vector3(j*1.25f-1.25f,3+j*.8f,1.8f);pipe.transform.localScale=new Vector3(.8f,3+j*.8f,.8f);pipe.GetComponent<Renderer>().sharedMaterial=rust;
                for(int ring=0;ring<3;ring++){var band=GameObject.CreatePrimitive(PrimitiveType.Cylinder);band.name="Pipe_joint";band.transform.SetParent(transform.parent,false);band.transform.position=pipe.transform.position+Vector3.up*(ring-1)*1.7f;band.transform.localScale=new Vector3(1.05f,.08f,1.05f);band.GetComponent<Renderer>().sharedMaterial=steel;}
            }
        }
        for(int i=0;i<6;i++)
        {
            var beam=GameObject.CreatePrimitive(PrimitiveType.Cube);beam.name="Abandoned_service_gantry";beam.transform.SetParent(transform.parent,false);beam.transform.position=new Vector3(-23,7, -10+i*9);beam.transform.localScale=new Vector3(1,14,1);beam.GetComponent<Renderer>().sharedMaterial=steel;
            var duct=GameObject.CreatePrimitive(PrimitiveType.Cube);duct.name="Overhead_duct";duct.transform.SetParent(transform.parent,false);duct.transform.position=new Vector3(-23,13,-6+i*9);duct.transform.localScale=new Vector3(2,1.2f,10);duct.GetComponent<Renderer>().sharedMaterial=rust;
        }
        initialized=true;
    }
    void Update()
    {
        if(!initialized)return;
        bool lower=player.weather.otherSide>.5f;
        if(lower!=lowerStyle){lowerStyle=lower;player.field.SetMaterial(lower?whiteMaterial:upperMaterial);}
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
            if(exploreTime>4&&!cuePlayed){cuePlayed=true;player.weather.PlayPressureRelease(sites[0]+Vector3.up*3);}
            player.field.quake=exploreTime>4&&exploreTime<5.2f?.16f:0;
            ExplorationComplete=exploreTime>=minimumExploreSeconds&&(ObservedCount>=1||(exploreTime>=20&&exploredDistance>=24));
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
            if(Time.time-formedAt<4){text="the ground remembers";help=pad?"left stick / move     × / jump     right stick / look":"W A S D / move     space / jump     mouse / look     esc / release";}
            else if(!ExplorationComplete){text="";for(int i=0;i<sites.Length;i++){Vector3 d=player.transform.position-sites[i];d.y=0;if(d.magnitude<5.5f&&observed[i]<observationSeconds)text="the pressure is changing";}}
            else if(player.DistanceToMechanism()<player.triggerRadius){text="let go of this side";help=pad?"squeeze R2":"hold space";}
            else text="something beneath you has shifted";
        }
        else if(p==LiminalMechanismController.Phase.Arming){text="";help="";}
        if(p==LiminalMechanismController.Phase.FreeLower&&player.chapterTwo)text=player.chapterTwo.Caption(pad,out help);
        if((p==LiminalMechanismController.Phase.FreeGallery||p==LiminalMechanismController.Phase.FreeAftermath)&&player.journey)text=player.journey.Caption(pad,out help);
        if(p==LiminalMechanismController.Phase.FreeSecret)text="you found what the ground forgot";
        if(p==LiminalMechanismController.Phase.FreeAftermath && player.journey && text.Length>0){
            var saved=GUI.color;
            int size=Mathf.Clamp(Screen.height/44,16,44);
            float h=size*4.4f,y=Screen.height-h;
            GUI.color=new Color(.035f,.044f,.052f,.96f);
            GUI.DrawTexture(new Rect(0,y,Screen.width,h),Texture2D.whiteTexture);GUI.color=saved;
            int prior=caption.fontSize;caption.fontSize=size;
            GUI.Label(new Rect(0,y+size*.45f,Screen.width,size*1.5f),text,caption);
            caption.fontSize=size*4/5;
            GUI.Label(new Rect(0,y+size*2.1f,Screen.width,size*1.45f),(player.journey.EndingComplete?"END     /     ":"")+help,caption);
            caption.fontSize=prior;return;
        }
        GUI.Label(new Rect(0,Screen.height-108,Screen.width,30),text,caption);
        GUI.Label(new Rect(0,Screen.height-77,Screen.width,24),help,small);
        float v=(p==LiminalMechanismController.Phase.Dormant||p==LiminalMechanismController.Phase.Forming)?player.life:p==LiminalMechanismController.Phase.Arming?player.mechanismProgress:-1;
        if(v>=0){Color old=GUI.color;GUI.color=new Color(.72f,.72f,.64f,.55f);GUI.DrawTexture(new Rect(Screen.width*.5f-44,Screen.height-43,88*v,1),Texture2D.whiteTexture);GUI.color=old;}
    }
    void OnDestroy(){if(ink)Destroy(ink);if(whiteMaterial)Destroy(whiteMaterial);if(rust)Destroy(rust);if(steel)Destroy(steel);}
}

