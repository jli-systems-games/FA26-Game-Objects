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
    Mesh livingMesh;
    public void SetTouchInput(bool held){externalTouch=held;}
    public Vector3 SiteWorld(int index){return WorldRoot.TransformPoint(sitePositions[index]);}
    public Vector3 HeartWorld {get{return WorldRoot.TransformPoint(new Vector3(0,0,10));}}
    void Start()
    {
        if(!player)player=GetComponent<LiminalMechanismController>();
        var world=new GameObject("SCENE_TWO__CONCRETE_LEARNS_TO_LIVE");WorldRoot=world.transform;WorldRoot.SetParent(transform.parent,false);WorldRoot.position=new Vector3(0,-2.7f,0);WorldRoot.rotation=Quaternion.Euler(180,0,0);
        var concrete=new Material(Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"M_Illustrated"));concrete.SetFloat("_Industrial",0);concrete.SetColor("_BaseColor",new Color(.86f,.88f,.83f));owned.Add(concrete);livingMesh=BuildLifeMesh();
        var life=Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"M_AuthoredLife");
        for(int i=0;i<3;i++)
        {
            var o=new Organism();organisms[i]=o;o.root=new GameObject("Life_in_the_seam_"+i).transform;o.root.SetParent(WorldRoot,false);o.root.localPosition=sitePositions[i];o.pigment=life;
            // Broken, low concrete shells leave room to walk around and approach.
            for(int j=0;j<4;j++){float angle=j*Mathf.PI*.5f;var slab=Block("Split_concrete_shell",o.root,new Vector3(Mathf.Cos(angle)*2.2f,.18f,Mathf.Sin(angle)*2.2f),new Vector3(1.4f,.36f,1.1f),concrete,true);slab.localRotation=Quaternion.Euler(0,j*90+11,0);}
            for(int j=0;j<9;j++)
            {
                float a=j*2.39996f;Vector3 pos=new Vector3(Mathf.Cos(a)*(.7f+j*.08f),.7f+j*.18f,Mathf.Sin(a)*(.7f+j*.08f));
                Vector3 size=new Vector3(.48f+j*.025f,1.2f+j*.16f,.55f);
                var piece=Block("Geometric_life_fragment_"+j,o.root,pos,size,o.pigment,false);piece.GetComponent<MeshFilter>().sharedMesh=livingMesh;piece.localRotation=Quaternion.Euler(Mathf.Sin(a)*18,j*37,Mathf.Cos(a)*22);
                o.pieces.Add(piece);o.positions.Add(pos);o.scales.Add(size);
            }
        }
        // Offset the openings so the silhouettes read in depth from the arrival point.
        for(int i=0;i<5;i++)
        {
            float z=39+i*9;
            float offset=Mathf.Sin(i*.85f)*8;
            Block("Casting_pier",WorldRoot,new Vector3(offset-11,11,z),new Vector3(4,22,4),concrete,false);
            Block("Casting_pier",WorldRoot,new Vector3(offset+11,11,z),new Vector3(4,22,4),concrete,false);
            Block("Casting_lintel",WorldRoot,new Vector3(offset,22,z),new Vector3(26,3,4),concrete,false);
        }
        // Monumental broken ribs frame an open, traversable negative space.
        for(int i=0;i<6;i++)
        {
            float z=-26+i*12;float h=12+i*3;
            Block("Distant_concrete_rib_L",WorldRoot,new Vector3(-30-i*2,h*.5f,z),new Vector3(3,h,6),concrete,true);
            Block("Distant_concrete_rib_R",WorldRoot,new Vector3(30+i*2,h*.5f,z),new Vector3(3,h,6),concrete,true);
            if(i%2==0)Block("Unfinished_beam",WorldRoot,new Vector3(-17,h,z),new Vector3(24,2.4f,4),concrete,true);
        }
        // Discontinuous fragments suggest a route without signs, arrows or invisible walls.
        for(int i=0;i<26;i++)
        {
            float z=-33+i*2.3f;float x=Mathf.Sin(i*.29f)*5;
            Block("Stone_memory_"+i,WorldRoot,new Vector3(x,.08f,z),new Vector3(.32f,.16f,.8f),concrete,false);
        }
        // Repeated terraces echo the architecture while leaving the middle open.
        for(int row=0;row<3;row++)for(int step=0;step<7;step++)
        {
            float y=1.2f+step*.8f;float side=row%2==0?-1:1;
            Block("Impossible_terrace",WorldRoot,new Vector3(side*(23+step*.9f),y,-12+row*18),new Vector3(8,.5f,7),concrete,true);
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
        AwakenedCount=0;Complete=false;TouchFeedback=0;entryTime=-1;externalTouch=false;
        if(organisms[0]!=null)foreach(var o in organisms)o.charge=0;
        if(WorldRoot)WorldRoot.gameObject.SetActive(false);
    }
    void Update()
    {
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
            if(free&&d.magnitude<4&&held&&o.charge<1){o.charge=Mathf.MoveTowards(o.charge,1,Time.deltaTime/Mathf.Max(.1f,touchSeconds));TouchFeedback=.08f+.13f*o.charge;}
            if(o.charge>=1)AwakenedCount++;
            
            for(int j=0;j<o.pieces.Count;j++)
            {
                float life=.25f+.75f*o.charge;float breath=Mathf.Sin(Time.time*(.65f+o.charge*.35f)+j*.55f)*.025f*life;
                Vector3 scale=o.scales[j];scale.y*=life+breath;
                o.pieces[j].localScale=scale;var pos=o.positions[j];pos.y=pos.y*life+breath;o.pieces[j].localPosition=pos;
            }
        }
        float growth=AwakenedCount/3f;
        heart.localScale=Vector3.Lerp(new Vector3(1.2f,.18f,1.2f),new Vector3(2.2f,4.5f,2.2f),growth);heart.localPosition=new Vector3(0,heart.localScale.y*.5f,10);
        Vector3 toHeart=player.transform.position-HeartWorld;toHeart.y=0;
        if(free&&AwakenedCount==3&&toHeart.magnitude<4)Complete=true;
    }
    public string Caption(bool pad,out string hint)
    {
        hint="";if(!Active||player.phase!=LiminalMechanismController.Phase.FreeLower)return "";
        if(Complete)return "the ground is no longer alone";
        foreach(var o in organisms){Vector3 d=player.transform.position-o.root.position;d.y=0;if(d.magnitude<4&&o.charge<1){hint=pad?"hold R2":"hold E";return "give it time";}}
        if(AwakenedCount==3)return "something has gathered between them";
        if(Time.time-entryTime<8)return "II   /   what the concrete kept";
        return "";
    }
    void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);if(WorldRoot)Destroy(WorldRoot.gameObject);if(livingMesh)Destroy(livingMesh);}
}
