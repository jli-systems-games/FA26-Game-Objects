using UnityEngine;

// Original, seamless ambient score; independent of spatial wind and thunder.
public sealed class LiminalAmbientScore : MonoBehaviour
{
    public LiminalMechanismController player;
    [Range(0,1)] public float volume=.85f;
    public bool musicEnabled=true;
    public bool IsPlaying {get{return dark&&dark.isPlaying&&musicEnabled;}}
    public float SampleEnergy {get;private set;}
    AudioSource dark,warm;AudioClip darkClip,warmClip;
    AudioSource call, chamber;
    bool answered;
    AudioClip knock,whistle;
    float nextCall;
    bool surround;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ConfigureOutput(){
        var mode=AudioSettings.driverCapabilities;
        if(mode!=AudioSpeakerMode.Mode5point1 && mode!=AudioSpeakerMode.Mode7point1)return;
        var cfg=AudioSettings.GetConfiguration();
        if(cfg.speakerMode==AudioSpeakerMode.Mode5point1)return;
        cfg.speakerMode=AudioSpeakerMode.Mode5point1;
        if(!AudioSettings.Reset(cfg))Debug.LogWarning("Surround unavailable, keeping device output");
    }
#endif
    AudioClip Signal(bool soft){
        const int rate=24000;
        var data=new float[rate*2];
        for(int i=0;i<data.Length;i++){
            float t=i/(float)rate;
            for(int j=0;j<2;j++){
                float x=t-j*(soft?.58f:.37f);
                if(x<0)continue;
                float f=soft?(j==0?523:392):126;
                float a=2*Mathf.PI*f*x;
                data[i]+=(Mathf.Sin(a)+.29f*Mathf.Sin(a*2.013f))*
                    Mathf.Min(1,x*(soft?13:450))*Mathf.Exp(-x*(soft?4:12))*(soft?.32f:.52f);
            }
        }
        var clip=AudioClip.Create(soft?"Two notes":"Knock below",data.Length,1,rate,false);
        clip.SetData(data,0);return clip;
    }
    void SoundTrail(){
        bool upper=player.phase==LiminalMechanismController.Phase.FreeUpper&&player.presentation&&player.presentation.ObservedCount<3;
        bool lower=player.phase==LiminalMechanismController.Phase.FreeLower&&player.chapterTwo&&player.chapterTwo.Active&&!player.chapterTwo.Complete;
        if(!upper&&!lower){if(call.isPlaying)call.Stop();return;}
        if(Time.time<nextCall)return;
        Vector3 target=upper?player.presentation.sites[player.presentation.ObservedCount]:player.chapterTwo.SoundTarget();
        call.transform.position=target+player.transform.up*(upper?-.35f:1.6f);
        call.clip=upper?knock:whistle;
        float distance=Vector3.Distance(target,player.transform.position);
        call.volume=Mathf.Lerp(.66f,.31f,Mathf.Clamp01(distance/32));
        call.Play();nextCall=Time.time+Mathf.Lerp(2.6f,5,Mathf.Clamp01(distance/30));
    }
    void Start()
    {
        if(!player)player=GetComponent<LiminalMechanismController>();
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        surround=AudioSettings.GetConfiguration().speakerMode==AudioSpeakerMode.Mode5point1;
        Debug.Log("Body audio output: "+AudioSettings.GetConfiguration().speakerMode);
#endif
        call=new GameObject("Listening point").AddComponent<AudioSource>();
        call.transform.SetParent(transform.parent,false);call.playOnAwake=false;
        call.spatialBlend=1;call.dopplerLevel=0;call.rolloffMode=AudioRolloffMode.Linear;call.minDistance=4;call.maxDistance=85;
        knock=Signal(false);whistle=Signal(true);
        darkClip=BuildLoop(false);warmClip=BuildLoop(true);
        chamber=Voice(Resources.Load<AudioClip>("LiminalPlayable/TwoKnocks"));
        chamber.loop=false;
        dark=Voice(darkClip);warm=Voice(warmClip);
    }
    AudioSource Voice(AudioClip clip){var a=gameObject.AddComponent<AudioSource>();a.clip=clip;a.loop=true;a.playOnAwake=false;a.spatialBlend=0;a.volume=0;a.priority=80;return a;}
    void Update()
    {
        if(Time.timeScale==0){return;}
        if(player.readDeviceInput&&Input.GetKeyDown(KeyCode.M))musicEnabled=!musicEnabled;
        if(!dark.isPlaying)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if(!player.weather.AudioStarted)return;
#endif
            dark.Play();
            warm.Play();
        }
        SoundTrail();
        float opening=player.phase==LiminalMechanismController.Phase.FreeLower||player.phase==LiminalMechanismController.Phase.FreeAftermath?.85f:player.phase==LiminalMechanismController.Phase.FreeGallery?.35f:0;
        float gain=musicEnabled?volume:0;
        bool ready=player.phase==LiminalMechanismController.Phase.FreeAftermath && player.journey && player.journey.ThreadsJoined==2;
        if(ready && !answered && chamber.clip) chamber.Play();
        if(!ready && answered) chamber.Stop();
        answered=ready;
        chamber.volume=gain*.88f;
        if(chamber.isPlaying)gain*=.20f;
        dark.volume=Mathf.MoveTowards(dark.volume,gain*(1-opening*.7f),Time.deltaTime*.12f);
        warm.volume=Mathf.MoveTowards(warm.volume,gain*opening,Time.deltaTime*.12f);
    }
    AudioClip BuildLoop(bool bright)
    {
        const int rate=22050,seconds=24;int count=rate*seconds;int channels=surround?6:2;var data=new float[count*channels];
        int[] notes=bright?new[]{0,7,12,14,19,24,26,31}:new[]{0,7,10,15,19,22,27,31};
        for(int i=0;i<count;i++)
        {
            double t=i/(double)rate;double left=0,right=0;
            for(int n=0;n<notes.Length;n++)
            {
                // Integral cycles over the loop prevent discontinuities at the seam.
                double hz=65.4063913251*System.Math.Pow(2,notes[n]/12.0);double cycles=System.Math.Round(hz*seconds);
                double angle=2*System.Math.PI*cycles*t/seconds;
                double breath=.55+.22*System.Math.Sin(2*System.Math.PI*t/seconds+n*.8);
                double gain=.14/(1+n*.5);
                double note=(System.Math.Sin(angle)+.15*System.Math.Sin(angle*2))*.8;
                left+=note*gain*breath*(.7+.3*System.Math.Sin(n+1));right+=note*gain*breath*(.7+.3*System.Math.Cos(n+1));
                if(n>=3){double pulse=System.Math.Pow(System.Math.Max(0,System.Math.Sin(2*System.Math.PI*t/(seconds/4)+n)),10);left+=note*pulse*.018;right+=note*pulse*.018;}
            }
            int k=i*channels;data[k]=(float)left;data[k+1]=(float)right;
            if(surround){
                data[k+2]=(float)((left+right)*.12);
                data[k+3]=.028f*Mathf.Sin(2*Mathf.PI*49*(float)t);
            }
        }
        if(surround)for(int i=0;i<count;i++){
            int k=i*6;
            data[k+4]=.40f*data[((i+count-3157)%count)*6+1];
            data[k+5]=.40f*data[((i+count-4921)%count)*6];
        }
        float energy=0;for(int i=0;i<data.Length;i++)energy+=data[i]*data[i];SampleEnergy=Mathf.Sqrt(energy/data.Length);
        var clip=AudioClip.Create(bright?"Common_ground_ambient":"Concrete_memory_ambient",count,channels,rate,false);clip.SetData(data,0);return clip;
    }
    void OnDestroy(){if(call)Destroy(call.gameObject);if(knock)Destroy(knock);if(whistle)Destroy(whistle);if(darkClip)Destroy(darkClip);if(warmClip)Destroy(warmClip);}
}
