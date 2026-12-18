using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Chapter two occupies the underside of the SAME slab field, in an inverted local frame.
public sealed class SceneTwoLivingConcrete : MonoBehaviour
{
    public LiminalMechanismController player;
    public float touchSeconds=3.5f;
    public int AwakenedCount {get;private set;}
    public bool Complete {get;private set;}
    public bool Active {get;private set;}
    public float TouchFeedback {get;private set;}
    public readonly Vector3[] sitePositions={new Vector3(-14,0,-18),new Vector3(14,0,3),new Vector3(-6,0,25)};
    public Transform WorldRoot {get;private set;}
    sealed class Organism {public Transform root;public Material pigment;public float charge;public readonly List<Transform> pieces=new List<Transform>();public readonly List<Vector3> positions=new List<Vector3>();public readonly List<Vector3> scales=new List<Vector3>();}
    Organism[] organisms=new Organism[3];
    Transform heart;Material heartMaterial;float entryTime=-1;bool externalTouch;
    readonly List<Material> owned=new List<Material>();
    Mesh livingMesh,arches;
    int escort=-1,delivered;
    readonly Transform[] trail=new Transform[14];
    int trailColor=-1;
    void TraceVoice(){
        if(Complete){foreach(var piece in trail)piece.gameObject.SetActive(false);return;}
        Vector3 target=SoundTarget();
        int voice=escort;
        if(voice<0)for(int i=0;i<3;i++)if((target-SiteWorld(i)).sqrMagnitude<.01f)voice=i;
        if(voice<0)return;
        Vector3 origin=WorldRoot.InverseTransformPoint(transform.position);
        Vector3 delta=WorldRoot.InverseTransformPoint(target)-origin;delta.y=0;
        float distance=delta.magnitude;
        Vector3 side=Vector3.Cross(Vector3.up,delta.normalized);
        for(int i=0;i<trail.Length;i++){
            Transform piece=trail[i];
            if(trailColor!=voice)piece.GetComponent<Renderer>().sharedMaterial=organisms[voice].pigment;
            piece.gameObject.SetActive(distance>3.25f);
            float t=Mathf.Repeat((i+Time.time*1.8f)/trail.Length,1);
            Vector3 point=origin+delta*t+side*(.62f*Mathf.Sin(t*6.28f)*Mathf.Sin(t*3.14f));
            point.y=.32f+.21f*Mathf.Sin(t*10-Time.time*.8f)+.58f*t;
            piece.localPosition=point;
            piece.localRotation=Quaternion.Euler(36,Time.time*55+i*23,58);
            piece.localScale=new Vector3(.115f,.43f,.11f)*Mathf.Sin(t*Mathf.PI);
        }
        trailColor=voice;
    }
    readonly Vector3[] places={new Vector3(8,0,-13),new Vector3(-13,0,4),new Vector3(12,0,22)};
    readonly string[] memories={"Dad whistled twice when it was safe to come out.","She called again. This time I picked up.","We set a second place at the table."};
    readonly Transform[,] arcs=new Transform[3,21];
    bool heard;
    float phraseUntil;
    public Vector3 SoundTarget(){
        if(escort>=0)return heard?HeartWorld:Place;
        float nearest=float.MaxValue;Vector3 p=HeartWorld;
        foreach(var o in organisms)if(o.charge<1){
            float d=(o.root.position-transform.position).sqrMagnitude;
            if(d<nearest){nearest=d;p=o.root.position;}
        }
        return p;
    }
    Vector3 Place=>WorldRoot.TransformPoint(places[escort]);
    readonly Transform[] echoes=new Transform[3];
    public void SetTouchInput(bool held){externalTouch=held;}
    public Vector3 SiteWorld(int index){return WorldRoot.TransformPoint(sitePositions[index]);}
    public Vector3 HeartWorld {get{return WorldRoot.TransformPoint(new Vector3(0,0,10));}}
    void Start()
    {
        if(!player)player=GetComponent<LiminalMechanismController>();
        var world=new GameObject("SCENE_TWO__CONCRETE_LEARNS_TO_LIVE");WorldRoot=world.transform;WorldRoot.SetParent(transform.parent,false);WorldRoot.position=new Vector3(0,-2.7f,0);WorldRoot.rotation=Quaternion.Euler(180,0,0);
        var concrete=new Material(Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"M_Illustrated"));concrete.SetFloat("_Industrial",0);concrete.SetColor("_BaseColor",new Color(.86f,.88f,.83f));owned.Add(concrete);livingMesh=BuildLifeMesh();
        var life=Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"M_AuthoredLife");
        var dyes=new[]{Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"Ultraviolet"),Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"Vermilion"),life};
        for(int i=0;i<3;i++)
        {
            for(int k=0;k<21;k++){
                float a=(k-10)*.145f;
                var rib=Block("Listening shell",WorldRoot,places[i]+new Vector3(3.5f*Mathf.Sin(a),.4f+3.5f*Mathf.Cos(a),0),new Vector3(.26f,.58f,1.9f),concrete,false);
                rib.localRotation=Quaternion.Euler(0,0,-a*Mathf.Rad2Deg);
                arcs[i,k]=rib;
                Block("Inlay",rib,new Vector3(0,-.515f,0),new Vector3(.92f,.04f,.86f),dyes[i],false);
            }
            var o=new Organism();organisms[i]=o;o.root=new GameObject("Life_in_the_seam_"+i).transform;o.root.SetParent(WorldRoot,false);o.root.localPosition=sitePositions[i];o.pigment=dyes[i];
            var echo=echoes[i]=Block("Echo",WorldRoot,Vector3.zero,Vector3.one*.55f,dyes[i],false);
            echo.GetComponent<MeshFilter>().sharedMesh=livingMesh;echo.gameObject.SetActive(false);
            // Broken, low concrete shells leave room to walk around and approach.
            for(int j=0;j<4;j++){float angle=j*Mathf.PI*.5f;var slab=Block("Split_concrete_shell",o.root,new Vector3(Mathf.Cos(angle)*2.2f,.18f,Mathf.Sin(angle)*2.2f),new Vector3(1.4f,.36f,1.1f),concrete,true);slab.localRotation=Quaternion.Euler(0,j*90+11,0);}
            for(int j=0;j<28;j++)
            {
                float a=j*2.39996f;float t=j/27f;
                float radius=i==0?1.9f*(1-t):i==1?1+Mathf.Sin(6*t)*.75f:1.8f*t;
                Vector3 pos=new Vector3(Mathf.Cos(a)*radius,.9f+t*4,Mathf.Sin(a)*radius);
                Vector3 size=new Vector3(.24f+radius*.11f,1.9f+.7f*Mathf.Sin(a),.34f);
                var piece=Block("Geometric_life_fragment_"+j,o.root,pos,size,o.pigment,false);piece.GetComponent<MeshFilter>().sharedMesh=livingMesh;piece.localRotation=Quaternion.Euler(Mathf.Sin(a)*(i+1)*23,j*37,Mathf.Cos(a)*42);
                o.pieces.Add(piece);o.positions.Add(pos);o.scales.Add(size);
            }
        }
        // Offset the openings so the silhouettes read in depth from the arrival point.
        var vault=new WorksGeometry();vault.Conservatory(sitePositions);
        concrete.shader=Resources.Load<Shader>(LiminalPlayableBootstrap.ResourceRoot+"OffsetPress");
        concrete.SetColor("_Ink",new Color(.95f,.94f,1));concrete.SetFloat("_Paper",1);
        arches=vault.Finish(WorldRoot,"02   NEGATIVE",new[]{concrete,dyes[0],dyes[1],dyes[2]});
        for(int i=0;i<trail.Length;i++){
            trail[i]=Block("Drifting petal",WorldRoot,Vector3.zero,Vector3.zero,life,false);
            trail[i].GetComponent<MeshFilter>().sharedMesh=livingMesh;
        }
        heartMaterial=life;
        heart=Block("The_shared_body",WorldRoot,new Vector3(0,.12f,10),new Vector3(1.2f,.18f,1.2f),heartMaterial,false);
        heart.GetComponent<MeshFilter>().sharedMesh=livingMesh;
        WorldRoot.gameObject.SetActive(false);
    }
    static Mesh BuildLifeMesh()
    {
        const int rings=7,sides=7;var source=new Vector3[rings*sides];
        for(int r=0;r<rings;r++)for(int j=0;j<sides;j++)
        {
            float y=r/(float)(rings-1);float a=j*Mathf.PI*2/sides+y*.65f;
            float radius=.08f+.46f*Mathf.Sin(y*Mathf.PI);
            source[r*sides+j]=new Vector3(Mathf.Cos(a)*radius+Mathf.Sin(y*Mathf.PI)*.23f,y-.5f,Mathf.Sin(a)*radius);
        }
        var v=new List<Vector3>();var t=new List<int>();
        for(int r=0;r<rings-1;r++)for(int j=0;j<sides;j++)
        {
            int a=r*sides+j,b=r*sides+(j+1)%sides,c=(r+1)*sides+j,d=(r+1)*sides+(j+1)%sides;
            foreach(int idx in new[]{a,c,b,b,c,d}){t.Add(v.Count);v.Add(source[idx]);}
        }
        for(int j=0;j<sides;j++)foreach(var point in new[]{new Vector3(0,-.5f,0),source[(j+1)%sides],source[j],new Vector3(0,.5f,0),source[(rings-1)*sides+j],source[(rings-1)*sides+(j+1)%sides]}){t.Add(v.Count);v.Add(point);}
        var mesh=new Mesh{name="Faceted_living_concrete"};mesh.SetVertices(v);mesh.SetUVs(0,v.ConvertAll(p=>new Vector2(p.x+.5f+p.z*.4f,p.y+.5f)));mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
    }
    static Transform Block(string name,Transform parent,Vector3 position,Vector3 size,Material material,bool collision)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=position;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=material;
        if(!collision){var c=g.GetComponent<Collider>();c.enabled=false;Destroy(c);}return g.transform;
    }
    public void ResetChapter()
    {
        heard=false;phraseUntil=0;escort=-1;delivered=0;foreach(var e in echoes)if(e)e.gameObject.SetActive(false);AwakenedCount=0;Complete=false;TouchFeedback=0;entryTime=-1;externalTouch=false;
        if(organisms[0]!=null)foreach(var o in organisms)o.charge=0;
        if(WorldRoot)WorldRoot.gameObject.SetActive(false);
    }
    void Update()
    {
        if(Time.timeScale==0){return;}
        if(!WorldRoot)return;
        Active=player.weather.otherSide>.45f&&(player.phase==LiminalMechanismController.Phase.Falling||player.phase==LiminalMechanismController.Phase.Settling||player.phase==LiminalMechanismController.Phase.FreeLower);
        WorldRoot.gameObject.SetActive(Active);TouchFeedback=0;if(!Active)return;
        bool free=player.phase==LiminalMechanismController.Phase.FreeLower;
        if(free&&entryTime<0)entryTime=Time.time;
        bool held=externalTouch;
        if(player.readDeviceInput)
        {
            held=Input.GetKey(KeyCode.E);
#if ENABLE_INPUT_SYSTEM
            if(Gamepad.current!=null)held|=Gamepad.current.rightTrigger.ReadValue()>.2f;
#endif
        }
        AwakenedCount=0;
        foreach(var o in organisms)
        {
            Vector3 d=player.transform.position-o.root.position;d.y=0;
            if(free&&escort<0&&d.magnitude<4&&held&&o.charge<1){o.charge=Mathf.MoveTowards(o.charge,1,Time.deltaTime/Mathf.Max(.1f,touchSeconds));TouchFeedback=.08f+.13f*o.charge;}
            if(o.charge>=1){
                int k=System.Array.IndexOf(organisms,o);AwakenedCount++;
                var e=echoes[k];
                if(!e.gameObject.activeSelf){heard=false;escort=k;e.position=o.root.position+Vector3.down*2;e.gameObject.SetActive(true);}
                float orbit=Time.time*.67f+k*2.094f;
                var dest=escort==k?transform.position+player.playerCamera.transform.forward*1.7f+player.playerCamera.transform.right*.69f+transform.up*1.34f:HeartWorld+WorldRoot.TransformVector(new Vector3(2*Mathf.Cos(orbit),2+.46f*Mathf.Sin(orbit*2),2*Mathf.Sin(orbit)));
                e.position=Vector3.Lerp(e.position,dest,1-Mathf.Exp(-Time.deltaTime*5));
                e.localRotation=Quaternion.Euler(20,Time.time*65,34);
            }
            
            for(int j=0;j<o.pieces.Count;j++)
            {
                float life=.45f+.55f*o.charge;float breath=Mathf.Sin(Time.time*(.65f+o.charge*.35f)+j*.55f)*.025f*life;
                Vector3 scale=o.scales[j];scale.y*=life+breath;
                o.pieces[j].localScale=scale;var pos=o.positions[j];pos.y=pos.y*life+breath;o.pieces[j].localPosition=pos;
            }
        }
        if(free&&escort>=0&&!heard){
            var near=transform.position-Place;near.y=0;
            if(near.magnitude<3.6f&&!held){
                heard=true;phraseUntil=Time.time+4;
                player.weather.PlayPressureRelease(Place);
            }
        }
        for(int j=0;j<3;j++)for(int k=0;k<21;k++){
            bool active=j==escort;
            float a=(k-10)*.145f;
            float wave=Mathf.Sin(Time.time*2-k*.43f);
            var rib=arcs[j,k];
            float height=active?(heard?2.4f:.32f+.28f*wave):0;
            var pos=rib.localPosition;
            pos.y=Mathf.Lerp(pos.y,.4f+3.5f*Mathf.Cos(a)+height,1-Mathf.Exp(-Time.deltaTime*3));
            rib.localPosition=pos;
        }
        float growth=delivered/3f;
        heart.localScale=Vector3.Lerp(new Vector3(1.2f,.18f,1.2f),new Vector3(2.2f,4.5f,2.2f),growth);heart.localPosition=new Vector3(0,heart.localScale.y*.5f,10);
        Vector3 toHeart=player.transform.position-HeartWorld;toHeart.y=0;
        if(free&&escort>=0&&heard&&toHeart.magnitude<4&&!held){escort=-1;delivered++;TouchFeedback=.42f;player.weather.PlayPressureRelease(HeartWorld);}
        if(delivered==3)Complete=true;
        TraceVoice();
    }
    public string Caption(bool pad,out string hint)
    {
        hint="";if(!Active||player.phase!=LiminalMechanismController.Phase.FreeLower)return "";
        if(Complete)return "the ground is no longer alone";
        if(escort>=0){
            if(!heard){
                hint=LiminalFinalPresentation.Guide(player,Place);
                if(Vector3.Distance(transform.position,Place)<3.6f)hint=pad?"Release R2":"Release E";
                return "Follow the petals through the moving arch";
            }
            hint=LiminalFinalPresentation.Guide(player,HeartWorld);
            if(Time.time<phraseUntil)return memories[escort];
            if(Vector3.Distance(transform.position,HeartWorld)<4)hint=pad?"release R2":"release E";
            return "Echo "+(delivered+1)+" / 3     ·     Follow the petals back to the heart";
        }
        foreach(var o in organisms){Vector3 d=player.transform.position-o.root.position;d.y=0;if(d.magnitude<4&&o.charge<1){hint=(pad?"hold R2":"hold E")+"    "+Mathf.RoundToInt(o.charge*100)+"%";return "Wake the voice inside the concrete";}}
        float best=float.MaxValue;
        foreach(var o in organisms)if(o.charge<1){float dist=Vector3.Distance(o.root.position,transform.position);if(dist<best){best=dist;hint=LiminalFinalPresentation.Guide(player,o.root.position);}}
        return "Follow the petals to a voice     /     home  "+delivered+" / 3";
    }
    void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);if(WorldRoot)Destroy(WorldRoot.gameObject);if(arches)Destroy(arches);if(livingMesh)Destroy(livingMesh);}
}
