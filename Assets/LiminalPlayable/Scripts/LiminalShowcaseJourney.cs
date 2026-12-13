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
    public Vector3 MemoryWorld(int i){return GalleryOrigin+new Vector3(-14+i*14,0,7);}
    public Vector3 OfferingWorld {get{return EndingOrigin+new Vector3(0,0,7);}}
    public bool externalHeld;
    float[] presence=new float[3];Transform[] shutters=new Transform[3],labels=new Transform[3];
    Transform gallery,ending,shelter;float chapterTime,quietTime;int current;Vector3 previous;
    bool queued;readonly List<Object> owned=new List<Object>();Material paper,ink,white,pigment;
    void Start()
    {
        player=GetComponent<LiminalMechanismController>();
        white=new Material(Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"M_Illustrated"));white.SetFloat("_Industrial",0);owned.Add(white);
        ink=new Material(white);ink.SetColor("_BaseColor",new Color(.13f,.16f,.17f));owned.Add(ink);
        pigment=new Material(Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"M_LivingPigment"));pigment.SetColor("_ColorA",new Color(.74f,.43f,.46f));pigment.SetColor("_ColorB",new Color(.31f,.62f,.58f));pigment.SetFloat("_Growth",1);owned.Add(pigment);
        paper=Resources.Load<Material>(LiminalPlayableBootstrap.ResourceRoot+"M_PrintedMemory");
        BuildGallery();BuildEnding();gallery.gameObject.SetActive(false);ending.gameObject.SetActive(false);
        previous=transform.position;queued=startChapter>=3;
    }
    Transform Root(string name,Vector3 position){var g=new GameObject(name);g.transform.SetParent(transform.parent,false);g.transform.position=position;return g.transform;}
    Transform Box(string name,Transform parent,Vector3 p,Vector3 size,Material mat,bool solid=true)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=mat;
        if(!solid){var c=g.GetComponent<Collider>();c.enabled=false;Destroy(c);}return g.transform;
    }
    void Words(Transform parent,Vector3 point,string words,float size,Color color)
    {
        var g=new GameObject("Printed_words");g.transform.SetParent(parent,false);g.transform.localPosition=point;
        var text=g.AddComponent<TextMesh>();text.text=words;text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=64;text.characterSize=size;text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.color=color;
        text.GetComponent<MeshRenderer>().sharedMaterial=text.font.material;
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
            float u=x/(float)w,v=y/(float)h;float cx=.48f+Mathf.Sin(v*5+seed)*.055f;
            bool head=((u-cx)*(u-cx)/.014f+(v-.75f)*(v-.75f)/.008f)<1;
            bool torso=v>.20f&&v<.66f&&Mathf.Abs(u-cx)<(.10f+(v-.2f)*.15f);
            bool legs=v>.05f&&v<.26f&&(Mathf.Abs(u-cx-.065f)<.035f||Mathf.Abs(u-cx+.065f)<.035f);
            bool figure=head||torso||legs;
            float value=figure?.18f+grain*.13f:.73f+grain*.17f;
            if(!cutout&&((x%29<2)||(y%47<1)))value*=.76f;
            float edge=Mathf.Min(Mathf.Min(u,1-u),Mathf.Min(v,1-v));float alpha=cutout?(figure?1:0):Mathf.SmoothStep(0,1,edge*30+grain*.25f);
            pixels[y*w+x]=new Color(value*.95f,value*.94f,value*.85f,alpha);
        }
        texture.SetPixels32(pixels);texture.Apply();owned.Add(texture);return texture;
    }
    void BuildGallery()
    {
        gallery=Root("III__THE_UNCLASSIFIED_ARCHIVE",GalleryOrigin);
        Box("Archive_floor",gallery,new Vector3(0,-.5f,0),new Vector3(64,1,64),white);
        for(int row=0;row<4;row++)for(int side=-1;side<=1;side+=2)
        {
            Box("Archive_rib",gallery,new Vector3(side*27,6,-19+row*13),new Vector3(1.2f,12,2),ink);
            Box("Suspended_film_rail",gallery,new Vector3(0,10,-19+row*13),new Vector3(56,.6f,.7f),ink,false);
            Print(gallery,new Vector3(side*22,4,-16+row*12),new Vector2(6,7),row+side+8,false);
        }
        string[] tags={"NO RECORD","OUT OF CATEGORY","UNREADABLE"};
        for(int i=0;i<3;i++)
        {
            Vector3 site=new Vector3(-14+i*14,0,7);
            Box("Memory_plinth",gallery,site+new Vector3(0,.2f,1),new Vector3(7,.4f,4),white);
            Print(gallery,site+new Vector3(0,3,2),new Vector2(5,6),i+2,false);
            Print(gallery,site+new Vector3(.35f,3,1.7f),new Vector2(4,5.5f),i+2,true);
            shutters[i]=Box("Classification_shutter",gallery,site+new Vector3(0,3,1.3f),new Vector3(5.2f,6,.15f),ink,false);
            labels[i]=new GameObject("Label_to_unlearn").transform;labels[i].SetParent(gallery,false);labels[i].localPosition=site+new Vector3(0,4,.9f);
            Words(labels[i],Vector3.zero,tags[i],.18f,new Color(.79f,.75f,.65f));
        }
        Words(gallery,new Vector3(0,7,25),"A RECORD IS NOT A PERSON",.20f,new Color(.22f,.25f,.25f));
        for(int i=0;i<8;i++)Box("Exit_threshold",gallery,new Vector3(-7+i*2,.04f,23),new Vector3(1.1f,.08f,2),pigment,false);
    }
    void BuildEnding()
    {
        ending=Root("IV__A_PLACE_FOR_SOMEONE_ELSE",EndingOrigin);
        Box("Common_ground",ending,new Vector3(0,-.5f,0),new Vector3(70,1,70),white);
        for(int i=0;i<18;i++)
        {
            float a=i*Mathf.PI*2/18;float r=22+(i%3)*2;
            Box("Open_ring",ending,new Vector3(Mathf.Cos(a)*r,2+i%4,Mathf.Sin(a)*r),new Vector3(1.5f,4+(i%4)*2,1.5f),i%5==0?pigment:white);
        }
        Print(ending,new Vector3(0,1.5f,8),new Vector2(2,3),39,true);
        shelter=new GameObject("Shelter_made_of_your_body").transform;shelter.SetParent(ending,false);shelter.localPosition=new Vector3(0,0,8);
        Box("Shelter_left",shelter,new Vector3(-2,2,0),new Vector3(.45f,4,3),pigment,false);
        Box("Shelter_right",shelter,new Vector3(2,2,0),new Vector3(.45f,4,3),pigment,false);
        Box("Shelter_roof",shelter,new Vector3(0,4,0),new Vector3(4.5f,.45f,3),pigment,false);shelter.localScale=Vector3.zero;
        for(int i=0;i<9;i++)Print(ending,new Vector3(-12+i*3,.04f,19),new Vector2(1,1.8f),70+i,true);
    }
    public void BeginChapter(int chapter)
    {
        current=chapter;chapterTime=0;quietTime=0;gallery.gameObject.SetActive(chapter==3);ending.gameObject.SetActive(chapter==4);
        player.WarpToShowcase((chapter==3?GalleryOrigin:EndingOrigin)+new Vector3(0,.04f,-18),chapter==3?LiminalMechanismController.Phase.FreeGallery:LiminalMechanismController.Phase.FreeAftermath);
        player.weather.SetOtherSide(chapter==3?.55f:.8f);previous=transform.position;
    }
    public void ResetJourney(){current=0;Offering=0;EndingComplete=false;MemoriesRecovered=0;quietTime=0;for(int i=0;i<3;i++)presence[i]=0;if(gallery)gallery.gameObject.SetActive(false);if(ending)ending.gameObject.SetActive(false);}
    void Update()
    {
        if(!gallery)return;
        if(player.readDeviceInput)
        {
            if(Input.GetKeyDown(KeyCode.F2)){ResetJourney();player.EnterSecondSidePreview();}
            if(Input.GetKeyDown(KeyCode.F3))BeginChapter(3);
            if(Input.GetKeyDown(KeyCode.F4))BeginChapter(4);
        }
        if(queued){queued=false;BeginChapter(startChapter);}
        if(current==0&&player.chapterTwo&&player.chapterTwo.Complete&&player.phase==LiminalMechanismController.Phase.FreeLower)
        {chapterTime+=Time.deltaTime;if(chapterTime>3)BeginChapter(3);return;}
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
                if(d.magnitude<4&&!held&&speed<.7f)presence[i]=Mathf.Min(1,presence[i]+Time.deltaTime/Mathf.Max(.1f,presenceSeconds));
                if(presence[i]>=1)MemoriesRecovered++;
                var p=shutters[i].localPosition;p.y=3+presence[i]*6.5f;shutters[i].localPosition=p;
                labels[i].localScale=Vector3.one*(1-presence[i]);
            }
            Vector3 exit=transform.position-(GalleryOrigin+new Vector3(0,0,23));exit.y=0;
            if(MemoriesRecovered==3&&exit.magnitude<5)BeginChapter(4);
        }
        else if(current==4)
        {
            Vector3 d=transform.position-OfferingWorld;d.y=0;
            if(d.magnitude<4&&held&&!EndingComplete)Offering=Mathf.Min(1,Offering+Time.deltaTime/Mathf.Max(.1f,offeringSeconds));
            shelter.localScale=Vector3.one*Offering;
            if(Offering>=1){if(d.magnitude>5&&!held)quietTime+=Time.deltaTime;if(quietTime>1.8f)EndingComplete=true;}
        }
        if(transform.position.y< -12)BeginChapter(current);
    }
    public string Caption(bool pad,out string hint)
    {
        hint="";if(current==3)
        {
            if(MemoriesRecovered==3)return "the labels are gone. the passage is open.";
            for(int i=0;i<3;i++){Vector3 d=transform.position-MemoryWorld(i);d.y=0;if(d.magnitude<4){hint="release. stay for a moment.";return "you do not have to make them respond";}}
            return chapterTime<9?"III   /   outside the record":"";
        }
        if(current==4)
        {
            if(EndingComplete){hint="R / begin again";return "a body is given. humanity is practised.";}
            if(Offering>=1)return "leave room for someone else";
            Vector3 d=transform.position-OfferingWorld;d.y=0;if(d.magnitude<4){hint=pad?"hold R2":"hold E";return "make a place";}
            return chapterTime<9?"IV   /   what you choose to keep":"";
        }
        return "";
    }
    void OnDestroy(){foreach(var o in owned)if(o)Destroy(o);if(gallery)Destroy(gallery.gameObject);if(ending)Destroy(ending.gameObject);}
}
