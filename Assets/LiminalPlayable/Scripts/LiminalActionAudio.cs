using UnityEngine;

// Sound follows gameplay, so keyboard and DualSense have identical feedback timing.
public sealed class LiminalActionAudio : MonoBehaviour
{
    public LiminalMechanismController player;
    [Range(0,1)]public float volume=.8f;
    public int PlayedEvents {get;private set;}
    public bool Ready {get{return voice&&stone&&birth&&jump&&land&&touch;}}
    LiminalDualSenseSpeaker controllerSpeaker;
    AudioSource voice;AudioClip stone,birth,jump,land,touch;
    Vector3 previous;float lastLife,distance,lastBirth,lastTouch,lastJump,previousVelocity;bool descending;
    LiminalMechanismController.Phase lastPhase;
    void Start()
    {
        if(!player)player=GetComponent<LiminalMechanismController>();
        controllerSpeaker=GetComponent<LiminalDualSenseSpeaker>();if(!controllerSpeaker)controllerSpeaker=gameObject.AddComponent<LiminalDualSenseSpeaker>();
        voice=gameObject.AddComponent<AudioSource>();voice.playOnAwake=false;voice.spatialBlend=0;voice.volume=1;voice.priority=48;
        stone=Make("Concrete_foot",.14f,75,.8f);birth=Make("Concrete_separating",.32f,120,.9f);jump=Make("Body_lifting",.13f,170,.4f);land=Make("Concrete_weight",.25f,55,.85f);touch=Make("Living_response",.5f,260,.10f);
        previous=transform.position;lastLife=player.life;lastPhase=player.phase;
    }
    void Play(AudioClip clip,float gain,float pitch=1){if(!clip||!Application.isFocused)return;if(controllerSpeaker&&controllerSpeaker.TryPlay(clip,gain*volume,pitch)){PlayedEvents++;return;}voice.pitch=pitch;voice.PlayOneShot(clip,volume*gain);PlayedEvents++;}
    int lastValve,lastMemory;
    void LateUpdate()
    {
        if(Time.timeScale==0){return;}
        if(!Ready)return;
        float dt=Mathf.Max(.001f,Time.deltaTime);Vector3 delta=transform.position-previous;
        float vy=Vector3.Dot(delta,transform.up)/dt;
        bool movedNormally=delta.magnitude<1.5f;
        if(player.life>lastLife+.00001f&&Time.time-lastBirth>.22f){Play(birth,.45f,.75f+player.life*.25f);lastBirth=Time.time;}
        if(player.ControlsUnlocked&&movedNormally)
        {
            bool supported=Physics.SphereCast(transform.position+transform.up*.25f,.21f,-transform.up,out RaycastHit hit,.35f,1,QueryTriggerInteraction.Ignore);
            Vector3 horizontal=Vector3.ProjectOnPlane(delta,transform.up);
            if(vy>2&&previousVelocity<2&&Time.time-lastJump>.45f){Play(jump,.5f);lastJump=Time.time;}
            if(vy< -2)descending=true;
            if(descending&&supported&&vy<1){Play(land,.75f);descending=false;distance=0;}
            if(supported&&Mathf.Abs(vy)<1.5f){distance+=horizontal.magnitude;if(distance>.95f){distance%=.95f;Play(stone,.55f,(PlayedEvents%2==0)?.93f:1.05f);}}
        }
        else {distance=0;descending=false;}
        if(player.phase==LiminalMechanismController.Phase.Arming&&lastPhase!=player.phase)Play(birth,.8f,.6f);
        if(player.phase==LiminalMechanismController.Phase.Settling&&lastPhase!=player.phase)Play(land,1,.8f);
        if(player.chapterTwo&&player.chapterTwo.TouchFeedback>0&&Time.time-lastTouch>.65f){Play(touch,.5f,1+player.chapterTwo.AwakenedCount*.12f);lastTouch=Time.time;}
        if(player.presentation){
            int n=player.presentation.ObservedCount;
            if(n>lastValve)Play(land,.82f,.72f+n*.15f);
            lastValve=n;
        }
        if(player.journey){
            int n=player.journey.MemoriesRecovered;
            if(n>lastMemory)Play(touch,.73f,.8f+n*.22f);
            lastMemory=n;
        }
        previous=transform.position;lastLife=player.life;lastPhase=player.phase;previousVelocity=vy;
    }
    static AudioClip Make(string name,float length,float frequency,float grit)
    {
        const int rate=22050;int count=(int)(rate*length);float[] samples=new float[count];uint seed=193;float filtered=0;
        for(int i=0;i<count;i++)
        {
            float t=i/(float)rate,phase=i/(float)count;
            seed=1664525*seed+1013904223;float noise=(seed/(float)uint.MaxValue)*2-1;filtered=Mathf.Lerp(filtered,noise,.28f);
            float envelope=Mathf.Min(1,t/.012f)*Mathf.Pow(1-phase,2.3f);
            float tonal=Mathf.Sin(2*Mathf.PI*frequency*t)*.4f+Mathf.Sin(2*Mathf.PI*frequency*1.497f*t)*.16f;
            samples[i]=(filtered*grit+tonal*(1-grit*.6f))*envelope*.7f;
        }
        var clip=AudioClip.Create(name,count,1,rate,false);clip.SetData(samples,0);return clip;
    }
    void OnDisable(){if(voice)voice.Stop();}
    void OnDestroy(){foreach(var clip in new[]{stone,birth,jump,land,touch})if(clip)Destroy(clip);}
}
