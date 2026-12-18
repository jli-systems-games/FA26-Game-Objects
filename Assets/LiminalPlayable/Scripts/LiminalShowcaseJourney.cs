using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Showcase chapters III / IV. Original procedural printed images, no external imagery.
public sealed class LiminalShowcaseJourney : MonoBehaviour
{
    public LiminalMechanismController player;
    public float presenceSeconds=3,offeringSeconds=3;
    public int MemoriesRecovered {get;private set;}
    public bool EndingComplete {get;private set;}
    public float Offering {get;private set;}
    public int startChapter;
    public Vector3 GalleryOrigin {get{return new Vector3(240,0,0);}}
    public Vector3 EndingOrigin {get{return new Vector3(480,0,0);}}
    public Vector3 MemoryWorld(int i){return GalleryOrigin+new Vector3((i-1)*10,0,i==0?3:i==1?-3:8);}
    public Vector3 OfferingWorld {get{return EndingOrigin+new Vector3(0,0,7);}}
    public bool externalHeld;
    float[] presence=new float[3];Transform[] blooms=new Transform[3],labels=new Transform[3];
    Transform gallery,ending;float chapterTime,quietTime;int current;Vector3 previous;
    Transform archiveDoor;
    readonly Transform[,] leaves=new Transform[3,8];
    readonly Transform[,] ribs=new Transform[2,18];
    AudioSource archiveTone;
    int speaking=-1;
    float echoUntil;
    readonly string[] fragments={
        "My father taught me to whistle through my teeth.",
        "I kept the last message my sister left me.",
        "I always made enough rice for two."
    };
    bool queued;readonly List<Object> owned=new List<Object>();Material paper,ink,white,pigment;
    void Start()
    {
        player=GetComponent<LiminalMechanismController>();
        white=new Material(Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"M_Illustrated"));white.SetFloat("_Industrial",0);owned.Add(white);
        ink=new Material(white);ink.SetColor("_BaseColor",new Color(.13f,.16f,.17f));owned.Add(ink);
        pigment=Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"M_AuthoredLife");
        paper=Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"M_PrintedMemory");
        BuildEnding();BuildGallery();gallery.gameObject.SetActive(false);ending.gameObject.SetActive(false);
        previous=transform.position;queued=startChapter>=3;
    }
    Transform Root(string name,Vector3 position){var g=new GameObject(name);g.transform.SetParent(transform.parent,false);g.transform.position=position;return g.transform;}
    Transform Box(string name,Transform parent,Vector3 p,Vector3 size,Material mat,bool solid=true)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=mat;
        if(!solid){var c=g.GetComponent<Collider>();c.enabled=false;Destroy(c);}return g.transform;
    }
    void Print(Transform parent,Vector3 p,Vector2 size,int seed,bool cutout)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Quad);g.name=cutout?"Cut_paper_presence":"Film_contact_sheet";g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=new Vector3(size.x,size.y,1);
        var collider=g.GetComponent<Collider>();collider.enabled=false;Destroy(collider);
        var mat=new Material(paper);var texture=MakePrint(seed,cutout);mat.SetTexture("_BaseMap",texture);g.GetComponent<Renderer>().sharedMaterial=mat;owned.Add(mat);owned.Add(texture);
    }
    Texture2D MakePrint(int seed,bool cutout)
    {
        const int w=192,h=256;var texture=new Texture2D(w,h,TextureFormat.RGBA32,false);texture.wrapMode=TextureWrapMode.Clamp;var pixels=new Color32[w*h];uint state=(uint)(seed*531+41);
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)
        {
            state=1664525*state+1013904223;float grain=((state>>8)&255)/255f;
            float u=(x+.5f)/w,v=(y+.5f)/h;
            float wobble=Mathf.PerlinNoise(u*5+seed,v*6);
            float px=(u-.50f)*1.65f+.09f*Mathf.Sin(v*9+seed);
            float py=v-.50f;
            float contour=Mathf.Sqrt(px*px+py*py)*(1+.27f*wobble);
            float cut=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.36f,.48f,contour));
            float phase=(contour*32+.8f*wobble)%1;
            float ridge=(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.19f,.46f,Mathf.Abs(phase-.5f))))*(1-cut);
            float erasure=Mathf.SmoothStep(.43f,.65f,Mathf.PerlinNoise(u*10+seed,v*9));
            ridge*=.38f+.62f*erasure;
            Color stock=new Color(.76f,.76f,.69f);
            Color inkColor=new Color(.055f,.12f,.16f);
            Color pigmentColor=cutout?new Color(.19f,.74f,.70f):new Color(.77f,.83f,.28f);
            bool registration=(u<.065f&&v>.12f&&v<.85f&&y%21<3)||(v>.88f&&v<.91f&&u>.10f&&u<.43f);
            Color color=cutout?Color.Lerp(inkColor,pigmentColor,ridge):Color.Lerp(stock,inkColor,ridge*.93f);
            if(!cutout&&registration)color=pigmentColor;
            color*=.84f+grain*.12f+wobble*.16f;
            color.a=cutout?ridge*.92f:1;
            pixels[y*w+x]=color;
        }
        texture.SetPixels32(pixels);texture.Apply();owned.Add(texture);return texture;
    }
    Material Plate(int mode){
        var m=new Material(Resources.Load<Shader>(LiminalPlayableBootstrap.ResourceRoot+"ArchivePrint"));m.SetFloat("_Mode",mode);owned.Add(m);return m;
    }
    void BuildGallery()
    {
        gallery=Root("III__THE_UNCLASSIFIED_ARCHIVE",GalleryOrigin);
        archiveTone=gallery.gameObject.AddComponent<AudioSource>();archiveTone.playOnAwake=false;
        var wall=Plate(2);var black=Plate(3);
        Box("Archive_floor",gallery,new Vector3(0,-.5f,0),new Vector3(64,1,64),Plate(1));
        Box("Solar_negative",gallery,new Vector3(0,24,31),new Vector3(90,50,1),Plate(0),false);
        for(int side=-1;side<=1;side+=2){
            for(int j=0;j<18;j++){
                float z=-26+j*3;
                float x=side*(17+.9f*Mathf.Sin(j*.6f));
                ribs[(side+1)/2,j]=Box("Casting",gallery,new Vector3(x,11,z),new Vector3(2,32,1.7f),wall);
                Box("Shadow",gallery,new Vector3(side*20,12,z),new Vector3(1,34,3),black);
            }
            Box("Archive wing",gallery,new Vector3(side*12,2,24),new Vector3(18,4,2),black);
            Box("Guide",gallery,new Vector3(side*3,.01f,19),new Vector3(.06f,.015f,8),white,false);
            Box("Reveal",gallery,new Vector3(side*3,2.8f,22.95f),new Vector3(.07f,5.6f,.05f),white,false);
        }
        // Narrow blades catch the last light across the roof.
        for(int j=0;j<27;j++){
            float depth=-24+j*2;
            float tilt=8*Mathf.Sin(j*.3f);
            var blade=Box("Clerestory",gallery,new Vector3(0,17+tilt*.32f,depth),new Vector3(46,.36f,1.26f),wall,false);
            blade.localRotation=Quaternion.Euler(0,0,tilt);
        }
        Box("Vault",gallery,new Vector3(0,24,0),new Vector3(58,1,68),black,false);
        archiveDoor=Box("Archive_shutter",gallery,new Vector3(0,2.8f,24),new Vector3(6,5.6f,.65f),wall);
        for(int i=0;i<3;i++){
            Vector3 site=MemoryWorld(i)-GalleryOrigin;
            var root=blooms[i]=new GameObject("Living negative").transform;
            root.SetParent(gallery,false);root.localPosition=site+new Vector3(0,3,1);
            var mask=labels[i]=new GameObject("Binding").transform;mask.SetParent(gallery,false);mask.localPosition=root.localPosition;
            // A bound file unfolds into a pair of fans as the viewer stays.
            for(int k=0;k<8;k++){
                int sign=k%2==0?-1:1;
                var hinge=leaves[i,k]=new GameObject("Folio hinge").transform;
                hinge.SetParent(mask,false);
                hinge.localPosition=new Vector3(sign*1.4f,0,-1.06f+.31f*(k/2));
                float h=3.25f+.45f*(k/2);
                Box("Fold",hinge,new Vector3(-sign*.43f,0,0),new Vector3(.86f,h,.042f),k<2?wall:black,false);
                Box("Cut edge",hinge,new Vector3(-sign*.858f,0,0),new Vector3(.028f,h,.051f),spectrum[i],false);
                if(k<2){
                    Print(hinge,new Vector3(-sign*.43f,.26f,-.028f),new Vector2(.72f,1.04f),i+2,false);
                    for(int n=0;n<=i;n++)Box("Index",hinge,new Vector3(-sign*.43f,-.6f-.1f*n,-.03f),new Vector3(.47f,.028f,.014f),white,false);
                }
            }
            Print(gallery,site+new Vector3(0,.022f,0),new Vector2(2,3),i+2,false);
            gallery.GetChild(gallery.childCount-1).localRotation=Quaternion.Euler(90,0,0);
            for(int j=0;j<3;j++)Box("Registration",gallery,site+new Vector3(-.18f+j*.18f,.03f,-1.9f),new Vector3(.075f,.025f,.38f),white,false);
            Weave(root,i);root.GetComponent<MeshRenderer>().sharedMaterial=spectrum[i];
        }
    }
    void Weave(Transform root,int seed){
        var mesh=new Mesh{name="Unbound strands"};owned.Add(mesh);
        var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();
        for(int h=0;h<26;h++){
            float phase=h*2.39996f;
            for(int j=0;j<=80;j++){
                float t=j/80f, a=phase+(3+seed)*t+1.35f*Mathf.Sin(6*t+seed);
                float r=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*Mathf.PI)),.65f)*(.98f+.35f*Mathf.Cos(8*t+phase+seed));
                var center=new Vector3(Mathf.Cos(a)*r+.43f*Mathf.Sin(7*t+seed),5.7f*(t-.5f),.72f*r*Mathf.Sin(a));
                float w=.009f+.105f*r*(.55f+.45f*Mathf.Cos(phase+9*t));
                int k=v.Count;
                for(int e=0;e<=4;e++){
                    float b=a+e*Mathf.PI*.5f;
                    v.Add(center+w*new Vector3(Mathf.Cos(b),0,Mathf.Sin(b)));uv.Add(new Vector2(e*.25f,t));
                    if(e>0&&j>0)tri.AddRange(new[]{k+e-6,k+e-1,k+e,k+e-6,k+e,k+e-5});
                }
            }
        }
        mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(tri,0);mesh.RecalculateNormals();mesh.RecalculateTangents();
        root.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;root.gameObject.AddComponent<MeshRenderer>().sharedMaterial=pigment;
    }
    readonly Transform[] lives=new Transform[3], fans=new Transform[2];
    readonly float[] opened=new float[2];
    readonly LineRenderer[] paths=new LineRenderer[2];
    readonly AudioClip[] tones=new AudioClip[3];
    readonly Material[] spectrum=new Material[3];
    AudioSource choir;
    int first=-1,joined;
    bool carrying;
    float pulse,finale;
    Material horizon;
    public int ThreadsJoined => joined;
    float sunsetTint;
    void ResetSun(){
        sunsetTint=0;
        if(!horizon)return;
        horizon.SetFloat("_Choice",0);
        horizon.SetFloat("_Phase",0);
        for(int i=0;i<2;i++)if(paths[i])paths[i].sharedMaterial=white;
    }
    public float Response=>current==4?pulse:0;
    public int Joined=>joined;
    public bool ShowObjective=>joined<2;
    public bool CoralFirst=>first==1;
    public void DrawTrace(Rect box){
        var saved=GUI.matrix;var old=GUI.color;
        foreach(var line in paths){
            if(!line||line.positionCount<2)continue;
            Vector2 prev=box.center;
            for(int j=0;j<line.positionCount;j++){
                var p=line.GetPosition(j)-OfferingWorld;
                Vector2 q=box.center+new Vector2(Mathf.Clamp(p.x/35,-1,1)*box.width*.47f,-Mathf.Clamp(p.z/35,-1,1)*box.height*.47f);
                var diff=q-prev;GUI.matrix=saved;GUIUtility.RotateAroundPivot(Mathf.Atan2(diff.y,diff.x)*Mathf.Rad2Deg,prev);
                GUI.color=Color.black;GUI.DrawTexture(new Rect(prev.x,prev.y-3,diff.magnitude+1,6),Texture2D.whiteTexture);
                GUI.color=Color.white;GUI.DrawTexture(new Rect(prev.x,prev.y-1,diff.magnitude+1,2),Texture2D.whiteTexture);
                prev=q;
            }
        }
        GUI.matrix=saved;GUI.color=old;
    }
    public Vector3 Receiver(int i)=>EndingOrigin+new Vector3(i==0?-9:9,0,12);
    void Note(int i){
        pulse=.65f;
        if(choir){choir.pitch=1;choir.PlayOneShot(tones[i],.72f);}
    }
    Transform beacon;
    bool LookingAtDawn(){
        var sight=player.playerCamera.transform.forward;
        return sight.z>.78f&&Mathf.Abs(sight.y)<.52f;
    }
    string Bearing(Vector3 point){
        LiminalFinalPresentation.Mark(player,point+Vector3.up*1.4f,new Color(.82f,1,.15f));
        var dir=point-transform.position;dir.y=0;
        float a=Vector3.SignedAngle(Vector3.ProjectOnPlane(player.playerCamera.transform.forward,Vector3.up),dir,Vector3.up);
        if(Mathf.Abs(a)>145)return "turn around";
        if(Mathf.Abs(a)>23)return a>0?"turn right":"turn left";
        return "straight ahead";
    }
    void BuildEnding()
    {
        ending=Root("IV__A_PLACE_FOR_SOMEONE_ELSE",EndingOrigin);
        spectrum[0]=Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"Ultraviolet");
        spectrum[1]=Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"Vermilion");
        spectrum[2]=pigment;
        choir=ending.gameObject.AddComponent<AudioSource>();choir.spatialBlend=0;choir.playOnAwake=false;
        for(int i=0;i<3;i++){
            float hz=i==0?261.63f:i==1?392:329.63f;
            var samples=new float[24000*4];
            for(int j=0;j<samples.Length;j++){
                float t=j/24000f,a=t*hz*6.283185f;
                samples[j]=.24f*Mathf.Min(1,t*35)*Mathf.Exp(-1.45f*t)*(Mathf.Sin(a)+.42f*Mathf.Sin(2.003f*a)+.21f*Mathf.Sin(3*a));
            }
            tones[i]=AudioClip.Create("Answer",samples.Length,1,24000,false);tones[i].SetData(samples,0);owned.Add(tones[i]);
        }
        horizon=new Material(Resources.Load<Shader>(LiminalPlayableBootstrap.ResourceRoot+"Vesper"));owned.Add(horizon);
        Box("Still water",ending,new Vector3(0,-.5f,0),new Vector3(70,1,70),horizon);
        Box("Dusk",ending,new Vector3(0,26,34),new Vector3(72,56,1),horizon,false);
        Box("Return",ending,new Vector3(0,26,-34),new Vector3(72,56,1),horizon,false);
        var stone=Plate(3);
        for(int i=0;i<2;i++){
            int sign=i*2-1;
            Box("Haze",ending,new Vector3(sign*34,25,0),new Vector3(1,56,70),horizon,false);
            var pivot=fans[i]=new GameObject("Inverted horizon").transform;
            pivot.SetParent(ending,false);pivot.localPosition=new Vector3(sign*19,0,0);
            for(int j=0;j<21;j++){
                float h=12+6*Mathf.Cos(j*.38f+i)+j*.55f;
                Box("Fin",pivot,new Vector3(sign*2,h*.5f,-26+2.8f*j),new Vector3(3,h,1.55f),stone,false);
                Box("Imprint",pivot,new Vector3(sign*.46f,h*.72f,-26+2.8f*j),new Vector3(.12f,h*.38f,.6f),spectrum[i],false);
            }
            var line=paths[i]=new GameObject("Footprint").AddComponent<LineRenderer>();line.transform.SetParent(ending,false);
            line.generateLightingData=true;line.sharedMaterial=spectrum[i];line.widthMultiplier=.17f;line.numCornerVertices=3;line.positionCount=0;
        }
        for(int i=0;i<3;i++){
            var root=lives[i]=new GameObject("Witness_"+i).transform;root.SetParent(ending,false);
            root.localPosition=i==2?new Vector3(0,3,13):Receiver(i)-EndingOrigin+Vector3.up*3;
            for(int l=0;l<3;l++){
                var layer=new GameObject("Petal").transform;layer.SetParent(root,false);
                layer.localRotation=Quaternion.Euler(0,l*60,0);
                layer.gameObject.AddComponent<MeshFilter>().sharedMesh=Petals(i,l);
                layer.gameObject.AddComponent<MeshRenderer>().sharedMaterial=l==2?spectrum[(i+1)%3]:spectrum[i];
            }
        }
        beacon=new GameObject("Meeting point").transform;beacon.SetParent(ending,false);
        beacon.position=OfferingWorld+Vector3.up*.04f;
        for(int j=0;j<32;j++){
            float a=j*Mathf.PI/16;
            var mark=Box("Dial",beacon,new Vector3(Mathf.Sin(a),0,Mathf.Cos(a))*2.25f,new Vector3(.065f,.02f,j%8==0?.72f:.28f),white,false);
            mark.localRotation=Quaternion.Euler(0,j*11.25f,0);
        }
        Box("Thread",ending,new Vector3(0,.01f,-5),new Vector3(.045f,.015f,22),white,false);
    }
    Mesh Petals(int kind,int layer){
        var m=new Mesh{name="Strata"};owned.Add(m);
        var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();
        int count=kind==0?7:kind==1?12:5;
        for(int h=0;h<count;h++)for(int j=0;j<=64;j++){
            float t=j/64f, a=t*Mathf.PI, b=6.283185f*h/count+layer*.31f;
            float w=Mathf.Sin(a),r=(1.9f-.42f*layer)*w;
            if(kind==0){b+=a*.84f;r*=.55f+.55f*Mathf.Sin(2*a);}
            if(kind==1){b+=.32f*Mathf.Sin(4*a);r*=.9f+.34f*Mathf.Cos(4*a);}
            if(kind==2){b+=a*1.52f;r*=.86f+.4f*Mathf.Cos(3*a);}
            float y=(t-.5f)*(5.5f-layer*.48f)+w*.56f*Mathf.Sin(3*b);
            for(int e=0;e<=6;e++){
                float f=e/6f,q=b+(f-.5f)*4.4f/count;
                float radius=r+.21f*Mathf.Sin(f*Mathf.PI)*w;
                int k=v.Count;
                v.Add(new Vector3(radius*Mathf.Cos(q),y+.26f*w*f,radius*Mathf.Sin(q)));uv.Add(new Vector2(f,t));
                if(j>0&&e>0)tri.AddRange(new[]{k-8,k-1,k,k-8,k,k-7,k,k-1,k-8,k-7,k,k-8});
            }
        }
        // Duplicate the reverse face vertices so lighting on both sides survives normal averaging.
        int n=v.Count;v.AddRange(v.ToArray());uv.AddRange(uv.ToArray());
        for(int k=0;k<tri.Count;k++)if(k%12>=6)tri[k]+=n;
        m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(tri,0);m.RecalculateNormals();m.RecalculateTangents();return m;
    }
    void ClearCourt(){
        ResetSun();
        first=-1;joined=0;carrying=false;finale=pulse=Offering=quietTime=0;EndingComplete=false;
        for(int i=0;i<2;i++){opened[i]=0;if(paths[i])paths[i].positionCount=0;}
        if(choir)choir.Stop();
    }
    float DistanceTo(Vector3 spot){var d=transform.position-spot;d.y=0;return d.magnitude;}
    void Court(bool held){
        float dt=Time.deltaTime; pulse=Mathf.MoveTowards(pulse,0,dt*1.6f);
        float home=DistanceTo(OfferingWorld);
        beacon.localScale=Vector3.one*(1-finale)*(1+.045f*Mathf.Sin(chapterTime*3));
        beacon.gameObject.SetActive(finale<1);
        if(!carrying&&!held)Offering=Mathf.MoveTowards(Offering,0,dt*1.5f);
        if(joined<2){
            var path=paths[joined];
            if(!carrying&&home<4&&held){
                Offering=Mathf.MoveTowards(Offering,1,dt/1.1f);
                pulse=.15f+.13f*Offering;
                if(Offering>=1){carrying=true;Note(2);path.positionCount=1;path.SetPosition(0,OfferingWorld+Vector3.up*.08f);}
            }
            if(carrying){
                var point=transform.position;point.y=.07f;
                if(path.positionCount<1024&&Vector3.Distance(point,path.GetPosition(path.positionCount-1))>.18f){
                    path.positionCount++;path.SetPosition(path.positionCount-1,point);
                }
                for(int i=0;i<2;i++)if(i!=first&&DistanceTo(Receiver(i))<3.6f&&!held){
                    if(first<0)first=i;
                    path.sharedMaterial=spectrum[i];path.positionCount++;path.SetPosition(path.positionCount-1,Receiver(i)+Vector3.up*.08f);
                    joined++;carrying=false;Offering=0;Note(i);break;
                }
            }
        }else{
            if(finale==0){
                quietTime=home<4&&!held&&LookingAtDawn()?quietTime+dt:0;
                if(quietTime>1){finale=.001f;Note(first);choir.PlayOneShot(tones[2],.5f);}
            }else{
                float old=finale;finale=Mathf.MoveTowards(finale,1,dt/6);
                if(old<.48f&&finale>=.48f)Note(1-first);
                if(finale>=1)EndingComplete=true;
            }
        }
        float bloom=Mathf.SmoothStep(0,1,finale);
        sunsetTint=Mathf.MoveTowards(sunsetTint,first<0?0:first==0?-1:1,dt*.44f);
        horizon.SetFloat("_Phase",bloom);
        horizon.SetFloat("_Choice",sunsetTint);
        for(int i=0;i<3;i++){
            float t=chapterTime;
            if(i<2){
                opened[i]=Mathf.MoveTowards(opened[i],joined==2||first==i?1:0,dt*.56f);
                fans[i].localRotation=Quaternion.Euler(0,0,(i==0?-1:1)*(opened[i]*9+bloom*28));
            }
            float open=i==2?1+Offering*.12f:Mathf.SmoothStep(.24f,1.16f,opened[i]);
            float size=open*(1+.06f*Mathf.Sin(t*2+i))+bloom*(i==2?.82f:.36f);
            var body=lives[i];body.localScale=new Vector3(size,1+bloom*.8f,size);
            body.localRotation=Quaternion.Euler(bloom*24,t*(i==0?-10:12)+bloom*160,i==2?bloom*90:(i==0?-1:1)*(opened[i]*28+bloom*50));
            var pos=body.localPosition;pos.y=3+.16f*Mathf.Sin(t+i)+bloom*(i==2?1.9f:1);pos.z=i==2?13+bloom*10:12+bloom*9;body.localPosition=pos;
        }
    }
    string CourtCaption(bool pad,out string hint){
        hint="";
        if(EndingComplete){hint=pad?"CREATE   /   begin again":"R   /   begin again";return first==0?"the first voice was yours. the last was ours.":"someone else remembers the way you came.";}
        if(finale>0)return "";
        if(joined==2){
            if(DistanceTo(OfferingWorld)>=4){hint=Bearing(OfferingWorld);return "return to the white circle";}
            if(!LookingAtDawn()){hint=Bearing(OfferingWorld+Vector3.forward*28);return "face the sun";}
            return "let go. stay with them.";
        }
        if(carrying){
            for(int i=0;i<2;i++)if(i!=first&&DistanceTo(Receiver(i))<3.6f)return pad?"release R2":"release E";
            if(first<0){
                LiminalFinalPresentation.Mark(player,Receiver(0)+Vector3.up*2,new Color(.61f,.43f,1));
                LiminalFinalPresentation.Mark(player,Receiver(1)+Vector3.up*2,new Color(1,.28f,.35f));
                hint="Violet cools the dusk. Coral warms it.";return "Choose who receives your first thread";
            }
            hint=Bearing(Receiver(1-first));return first==0?"carry it to coral":"carry it to violet";
        }
        if(DistanceTo(OfferingWorld)<4){hint=(pad?"hold R2":"hold E")+"   /   "+Mathf.RoundToInt(Offering*100)+"%";return joined==0?"Take the first thread":"Take the second thread";}
        hint=Bearing(OfferingWorld);return joined==0?"IV   /   follow the white line":"return to the white circle";
    }

    // Two halves share a fully opaque interval so the world changes out of sight.
    int crossing;
    float progress;
    public bool Crossing => crossing != 0;
    void StartCrossing(int destination)
    {
        crossing=destination;
        progress=0;
    }
    void AdvanceCrossing()
    {
        float before=progress;
        progress=Mathf.Min(1,progress+Mathf.Min(Time.deltaTime,.05f)/(crossing==3?3.4f:2.65f));
        if(before<.5f && progress>=.5f) LoadChapter(crossing);
        if(progress>=1) crossing=0;
    }
    public void CarryCamera(ref Vector3 pos,ref Quaternion rot)
    {
        if(!Crossing)return;
        bool arriving=progress>=.5f;
        float leg=arriving?2*(1-progress):2*progress;
        float weight=Mathf.SmoothStep(0,1,leg);
        if(crossing==3){
            // Rise out of the inverted chamber and settle to eye level.
            pos+=transform.up*((arriving?.86f:1.12f)*weight);
            rot*=Quaternion.Euler((arriving?13:-18)*weight,0,(arriving?-6:6)*weight);
        }else if(!arriving){
            Vector3 gate=GalleryOrigin+new Vector3(0,pos.y-GalleryOrigin.y,25);
            Vector3 toward=gate-pos;
            if(toward.sqrMagnitude>.01f)
                rot=Quaternion.Slerp(rot,Quaternion.LookRotation(toward),weight);
            pos=Vector3.Lerp(pos,gate,weight*.8f);
        }
        pos+=rot*Vector3.forward*(arriving?-1.65f:crossing==3?.72f:0)*weight;
    }
    public void DrawCrossing()
    {
        float distance=Mathf.Abs(2*progress-1);
        float opacity=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.83f,.13f,distance));
        Color old=GUI.color;
        GUI.color=crossing==3?new Color(.78f,.77f,.86f,opacity):new Color(.96f,.78f,.64f,opacity);
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
        GUI.color=old;
    }
    public void BeginChapter(int chapter)
    {
        crossing=0;
        LoadChapter(chapter);
    }
    void LoadChapter(int chapter)
    {
        ClearCourt();speaking=-1;current=chapter;if(chapter==3){var p=archiveDoor.localPosition;p.y=MemoriesRecovered==3?9:2.8f;archiveDoor.localPosition=p;}chapterTime=0;quietTime=0;gallery.gameObject.SetActive(chapter==3);ending.gameObject.SetActive(chapter==4);
        player.WarpToShowcase((chapter==3?GalleryOrigin:EndingOrigin)+new Vector3(0,.04f,-18),chapter==3?LiminalMechanismController.Phase.FreeGallery:LiminalMechanismController.Phase.FreeAftermath);
        player.weather.SetOtherSide(chapter==3?.55f:.8f);previous=transform.position;
    }
    public void ResetJourney(){crossing=0;ClearCourt();chapterTime=0;current=0;Offering=0;EndingComplete=false;MemoriesRecovered=0;quietTime=0;for(int i=0;i<3;i++)presence[i]=0;if(gallery)gallery.gameObject.SetActive(false);if(ending)ending.gameObject.SetActive(false);}
    void Update()
    {
        if(Time.timeScale==0){return;}
        if(!gallery)return;
        if(Crossing){AdvanceCrossing();return;}
        if(player.readDeviceInput)
        {
            if(Input.GetKeyDown(KeyCode.F2)){ResetJourney();player.EnterSecondSidePreview();}
            if(Input.GetKeyDown(KeyCode.F3)||Input.GetKeyDown(KeyCode.Alpha3))BeginChapter(3);
            if(Input.GetKeyDown(KeyCode.F4)||Input.GetKeyDown(KeyCode.Alpha4))BeginChapter(4);
        }
        if(queued){queued=false;BeginChapter(startChapter);}
        if(current==0&&player.chapterTwo&&player.chapterTwo.Complete&&player.phase==LiminalMechanismController.Phase.FreeLower)
        {chapterTime+=Time.deltaTime;if(chapterTime>1.4f)StartCrossing(3);return;}
        if(current<3)return;
        chapterTime+=Time.deltaTime;
        bool held=externalHeld;
        if(player.readDeviceInput){held=Input.GetKey(KeyCode.E);
#if ENABLE_INPUT_SYSTEM
            if(Gamepad.current!=null)held|=Gamepad.current.rightTrigger.ReadValue()>.2f;
#endif
        }
        float speed=(transform.position-previous).magnitude/Mathf.Max(.001f,Time.deltaTime);previous=transform.position;
        if(current==3)
        {
            MemoriesRecovered=0;
            for(int i=0;i<3;i++)
            {
                Vector3 d=transform.position-MemoryWorld(i);d.y=0;
                float before=presence[i];
                if(d.magnitude<4&&!held&&speed<.7f&&Vector3.Dot(player.playerCamera.transform.forward,(blooms[i].position-player.playerCamera.transform.position).normalized)>.58f)presence[i]=Mathf.Min(1,presence[i]+Time.deltaTime/Mathf.Max(.1f,presenceSeconds));
                if(presence[i]>=1)MemoriesRecovered++;
                float u=Mathf.SmoothStep(0,1,presence[i]);
                float width=.85f+u*.61f+.04f*Mathf.Sin(chapterTime*1.6f+i);
                blooms[i].localScale=new Vector3(width,1,width);
                blooms[i].localRotation=Quaternion.Euler(0,14*Mathf.Sin(chapterTime*.5f+i)+u*110,0);
                if(before<1 && presence[i]>=1){
                    speaking=i;echoUntil=chapterTime+4.2f;
                    archiveTone.PlayOneShot(tones[i],.68f);
                }
                for(int k=0;k<8;k++){
                    int side=k%2==0?-1:1;
                    float open=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.065f*(k/2),.76f+.07f*(k/2),presence[i]));
                    float breath=Mathf.Sin(chapterTime*1.35f+i+k*.26f);
                    leaves[i,k].localRotation=Quaternion.Euler(0,side*(34+open*(124-21*(k/2))+3*breath),-side*open*(15+10*(k/2)));
                    leaves[i,k].localPosition=new Vector3(side*(1.4f+open*.9f),open*(.32f*breath+.46f*(k/2)),-1.06f+.31f*(k/2)+open*1.85f);
                }
            }
            float freedom=(presence[0]+presence[1]+presence[2])/3f;
            for(int j=0;j<18;j++)for(int side=0;side<2;side++){
                float sign=side*2-1;
                float wave=Mathf.Sin(j*.53f-chapterTime*.44f);
                var rib=ribs[side,j];
                rib.localRotation=Quaternion.Euler(0,sign*wave*6,sign*(14-28*freedom+wave*3));
                rib.localPosition=new Vector3(sign*(17+.9f*Mathf.Sin(j*.6f)+freedom*2),11+wave*1.6f,-26+j*3);

            }
            Vector3 exit=transform.position-(GalleryOrigin+new Vector3(0,0,23));exit.y=0;
            var doorPosition=archiveDoor.localPosition;
            doorPosition.y=Mathf.MoveTowards(doorPosition.y,MemoriesRecovered==3?9:2.8f,Time.deltaTime*5);
            archiveDoor.localPosition=doorPosition;
            if(MemoriesRecovered==3&&doorPosition.y>5.3f&&exit.magnitude<5)StartCrossing(4);
        }
        else if(current==4)Court(held);
        if(transform.position.y< -12)BeginChapter(current);
    }
    public string Caption(bool pad,out string hint)
    {
        hint="";if(current==3)
        {
            if(speaking>=0&&chapterTime<echoUntil){
                hint=MemoriesRecovered==3?"The passage is open":"Remembered    /    "+MemoriesRecovered+" of 3";
                return fragments[speaking];
            }
            if(MemoriesRecovered==3){hint=LiminalFinalPresentation.Guide(player,GalleryOrigin+Vector3.forward*23);return "the passage is open";}
            if(Vector3.Distance(transform.position,GalleryOrigin+new Vector3(0,0,23))<7)return (3-MemoriesRecovered)+" records still sealed";
            for(int i=0;i<3;i++){Vector3 d=transform.position-MemoryWorld(i);d.y=0;if(d.magnitude<4){if(presence[i]>=1)continue;LiminalFinalPresentation.Mark(player,blooms[i].position,Color.white);hint="stand still and keep it in view    "+Mathf.RoundToInt(100*presence[i])+"%";return "Stay and listen";}}
            for(int i=0;i<3;i++)if(presence[i]<1){hint=LiminalFinalPresentation.Guide(player,MemoryWorld(i));break;}
            return "Approach a folded file     "+MemoriesRecovered+" / 3";
        }
        if(current==4)return CourtCaption(pad,out hint);
        return "";
    }
    void OnDestroy(){foreach(var o in owned)if(o)Destroy(o);if(gallery)Destroy(gallery.gameObject);if(ending)Destroy(ending.gameObject);}
}

