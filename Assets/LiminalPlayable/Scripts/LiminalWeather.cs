using UnityEngine;
using UnityEngine.Rendering;

public sealed class LiminalWeather : MonoBehaviour
{
    public Transform follow;
    public Material skyTemplate,dustMaterial,lightningMaterial;
    public Light upperLight,lowerLight;
    public bool lightningEnabled=false;
    public float otherSide;
    Material sky;
    ParticleSystem ash;
    LineRenderer bolt;
    AudioSource wind,thunder;
    AudioClip windClip,thunderClip;
    float nextStrike=8,flashAge=99;
    bool audioStarted;
    public bool AudioStarted {get{return audioStarted;}}
    void Start()
    {
        lightningEnabled=false;
        sky=new Material(skyTemplate);RenderSettings.skybox=sky;
        var g=new GameObject("Windblown_ash");g.transform.SetParent(transform,false);ash=g.AddComponent<ParticleSystem>();
        var main=ash.main;main.playOnAwake=false;main.startLifetime=new ParticleSystem.MinMaxCurve(3,6);main.startSpeed=0;main.startSize=new ParticleSystem.MinMaxCurve(.025f,.09f);main.startColor=new Color(.63f,.60f,.51f,.45f);main.maxParticles=450;main.simulationSpace=ParticleSystemSimulationSpace.World;
        var shape=ash.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(65,16,60);
        var em=ash.emission;em.rateOverTime=55;
        var velocity=ash.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.World;velocity.x=new ParticleSystem.MinMaxCurve(-12,-8);velocity.y=new ParticleSystem.MinMaxCurve(-.2f,.2f);velocity.z=new ParticleSystem.MinMaxCurve(1,3);
        var r=g.GetComponent<ParticleSystemRenderer>();r.sharedMaterial=dustMaterial;r.renderMode=ParticleSystemRenderMode.Billboard;r.shadowCastingMode=ShadowCastingMode.Off;ash.Play();
        var lightning=new GameObject("Distant_lightning");lightning.transform.SetParent(transform,false);bolt=lightning.AddComponent<LineRenderer>();bolt.sharedMaterial=lightningMaterial;bolt.startWidth=.08f;bolt.endWidth=.015f;bolt.positionCount=9;bolt.useWorldSpace=true;bolt.enabled=false;
        windClip=Noise("Storm_wind",8,false);thunderClip=Noise("Distant_thunder",3,true);
        wind=gameObject.AddComponent<AudioSource>();wind.clip=windClip;wind.loop=true;wind.playOnAwake=false;wind.volume=.25f;
        thunder=gameObject.AddComponent<AudioSource>();thunder.clip=thunderClip;thunder.playOnAwake=false;thunder.volume=.18f;
    }
    public void PlayPressureRelease(Vector3 point){if(thunderClip)AudioSource.PlayClipAtPoint(thunderClip,point,.3f);}
    public void PlayGroundRumble(){if(thunder){thunder.volume=.35f;thunder.Play();}}
    public void StartAudioFromGesture(){if(!audioStarted&&wind){wind.Play();audioStarted=true;}}
    public void SetOtherSide(float p){otherSide=Mathf.Clamp01(p);}
    void Update()
    {
        if(Time.timeScale==0){return;}
        Color fog=Color.Lerp(new Color(.43f,.46f,.43f),new Color(.32f,.40f,.48f),otherSide);
        RenderSettings.fogColor=fog;RenderSettings.ambientLight=Color.Lerp(new Color(.30f,.32f,.29f),new Color(.22f,.28f,.35f),otherSide);
        if(sky){
            float factory=1-Mathf.SmoothStep(0,1,Mathf.Clamp01(otherSide*2));
            sky.SetColor("_Horizon",Color.Lerp(fog,new Color(.56f,.58f,.60f),factory));
            Color zenith=Color.Lerp(new Color(.22f,.25f,.24f),new Color(.15f,.21f,.29f),otherSide);
            sky.SetColor("_Zenith",Color.Lerp(zenith,new Color(.095f,.12f,.15f),factory));
        }
        if(ash&&follow)ash.transform.position=follow.position+new Vector3(20,otherSide>.5f?-4:4,-5);
        if(Time.time>=nextStrike&&lightningEnabled&&follow)
        {
            nextStrike=Time.time+Random.Range(11,19);flashAge=0;float sign=otherSide>.5f?-1:1;
            Vector3 start=follow.position+new Vector3(Random.Range(-30,30),90*sign,sign*95);
            for(int i=0;i<9;i++)bolt.SetPosition(i,start+new Vector3(i==0?0:Random.Range(-4,4),-i*8*sign,0));
            if(audioStarted)thunder.PlayDelayed(1.4f);
        }
        flashAge+=Time.deltaTime;bool flash=lightningEnabled&&(flashAge<.07f||(flashAge>.15f&&flashAge<.20f));
        if(bolt)bolt.enabled=flash;
        if(upperLight)upperLight.intensity=Mathf.Lerp(.90f,.03f,otherSide)+(flash?.65f*(1-otherSide):0);
        if(lowerLight)lowerLight.intensity=Mathf.Lerp(0,.95f,otherSide)+(flash?.65f*otherSide:0);
        if(wind)wind.volume=.22f+.06f*Mathf.Sin(Time.time*.4f);
    }
    static AudioClip Noise(string name,int seconds,bool thunder)
    {
        const int rate=22050;float[] data=new float[rate*seconds];float low=0;uint seed=74;
        for(int i=0;i<data.Length;i++){seed=1664525*seed+1013904223;float n=(seed/(float)uint.MaxValue)*2-1;low=Mathf.Lerp(low,n,thunder?.012f:.04f);float t=i/(float)data.Length;data[i]=low*(thunder?Mathf.Sin(Mathf.Min(1,t*8)*Mathf.PI*.5f)*Mathf.Pow(1-t,2)*3:.7f+.2f*Mathf.Sin(t*Mathf.PI*2));}
        for(int i=0;i<220;i++){data[i]*=i/220f;data[data.Length-1-i]*=i/220f;}var clip=AudioClip.Create(name,data.Length,1,rate,false);clip.SetData(data,0);return clip;
    }
    void OnDestroy(){if(sky)Destroy(sky);if(windClip)Destroy(windClip);if(thunderClip)Destroy(thunderClip);}
}

