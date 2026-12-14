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
    void Start()
    {
        if(!player)player=GetComponent<LiminalMechanismController>();
        darkClip=BuildLoop(false);warmClip=BuildLoop(true);
        dark=Voice(darkClip);warm=Voice(warmClip);
    }
    AudioSource Voice(AudioClip clip){var a=gameObject.AddComponent<AudioSource>();a.clip=clip;a.loop=true;a.playOnAwake=false;a.spatialBlend=0;a.volume=0;a.priority=80;return a;}
    void Update()
    {
        if(player.readDeviceInput&&Input.GetKeyDown(KeyCode.M))musicEnabled=!musicEnabled;
        if(!dark.isPlaying)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if(!player.weather.AudioStarted)return;
#endif
            dark.Play();
            warm.Play();
        }
        float opening=player.phase==LiminalMechanismController.Phase.FreeLower||player.phase==LiminalMechanismController.Phase.FreeAftermath?.85f:player.phase==LiminalMechanismController.Phase.FreeGallery?.35f:0;
        float gain=musicEnabled?volume:0;
        dark.volume=Mathf.MoveTowards(dark.volume,gain*(1-opening*.7f),Time.deltaTime*.12f);
        warm.volume=Mathf.MoveTowards(warm.volume,gain*opening,Time.deltaTime*.12f);
    }
    AudioClip BuildLoop(bool bright)
    {
        const int rate=22050,seconds=24;int count=rate*seconds;var data=new float[count*2];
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
            data[i*2]=(float)left;data[i*2+1]=(float)right;
        }
        float energy=0;for(int i=0;i<data.Length;i++)energy+=data[i]*data[i];SampleEnergy=Mathf.Sqrt(energy/data.Length);
        var clip=AudioClip.Create(bright?"Common_ground_ambient":"Concrete_memory_ambient",count,2,rate,false);clip.SetData(data,0);return clip;
    }
    void OnDestroy(){if(darkClip)Destroy(darkClip);if(warmClip)Destroy(warmClip);}
}
