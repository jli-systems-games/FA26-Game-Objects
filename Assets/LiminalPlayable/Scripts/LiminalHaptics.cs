using UnityEngine;
using UnityEngine.Events;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Gameplay envelope; a native DualSense backend can subscribe without changing the scene logic.
public sealed class LiminalHaptics : MonoBehaviour
{
    public LiminalMechanismController source;
    public bool feedbackEnabled=true;
    [Range(0,1)] public float intensity=.55f;
    [Range(0,1)] public float maximumStrength=.65f;
    public UnityEvent<float,float> onFeedback=new UnityEvent<float,float>();
    public UnityEvent<float> onTriggerResistanceRequested=new UnityEvent<float>();
    public float Low {get;private set;}
    public float High {get;private set;}
    public float RequestedResistance {get;private set;}
    LiminalMechanismController.Phase previous;
    Vector3 lastPosition;
    float lastLife,stepDistance,impactTime=-10;
    bool focused=true;
#if ENABLE_INPUT_SYSTEM
    Gamepad device;
#endif
    void Start(){if(!source)source=GetComponent<LiminalMechanismController>();previous=source.phase;lastPosition=source.transform.position;lastLife=source.life;}
    void LateUpdate()
    {
        if(Time.timeScale==0){StopFeedback();return;}
        if(!source)return;
        var phase=source.phase;
        float low=0,high=0,resistance=0;
        bool movingPhase=source.ControlsUnlocked;
        if(phase==LiminalMechanismController.Phase.Forming&&source.life>lastLife+.00001f)
        {
            float beat=Mathf.Pow(Mathf.Max(0,Mathf.Sin(Time.time*(5+source.life*3))),6);
            low=(.05f+beat*.20f)*source.life;
            high=(.5f+.5f*Mathf.Sin(Time.time*53))*.10f*source.life;
        }
        if(movingPhase)
        {
            Vector3 d=source.transform.position-lastPosition;d.y=0;
            stepDistance+=d.magnitude;
            if(stepDistance>=.85f){stepDistance%=.85f;impactTime=Time.time;}
        }
        else stepDistance=0;
        if(phase==LiminalMechanismController.Phase.Arming)
        {
            float p=source.mechanismProgress;
            low=.10f+p*.35f;high=(.5f+.5f*Mathf.Sin(Time.time*39))*.22f*p;
            resistance=p*.7f;
        }
        if(phase==LiminalMechanismController.Phase.Settling&&previous==LiminalMechanismController.Phase.Falling)impactTime=Time.time;
        float age=Time.time-impactTime;
        if(age<.22f&&phase!=LiminalMechanismController.Phase.Falling){float decay=Mathf.Exp(-age*22);low=Mathf.Max(low,.55f*decay);high=Mathf.Max(high,.25f*decay);}
        if(phase==LiminalMechanismController.Phase.Falling||phase==LiminalMechanismController.Phase.Dormant){low=high=resistance=0;impactTime=-10;}
        if(source.chapterTwo&&source.chapterTwo.Active){low=Mathf.Max(low,source.chapterTwo.TouchFeedback);high=Mathf.Max(high,source.chapterTwo.TouchFeedback*.35f);}
        if(source.presentation)low=Mathf.Max(low,source.presentation.PressureFeedback);
        if(source.journey){low=Mathf.Max(low,source.journey.Response);high=Mathf.Max(high,source.journey.Response*.48f);}
        if(!feedbackEnabled||!focused)low=high=resistance=0;
        Low=Mathf.Clamp(low*intensity,0,maximumStrength);High=Mathf.Clamp(high*intensity,0,maximumStrength);RequestedResistance=resistance;
        onFeedback.Invoke(Low,High);
        // This is a request only. Standard Unity rumble does not implement adaptive triggers.
        onTriggerResistanceRequested.Invoke(resistance);
#if ENABLE_INPUT_SYSTEM
        var current=Gamepad.current;
        if(device!=current){if(device!=null&&device.added)device.ResetHaptics();device=current;}
        if(device!=null&&device.added)device.SetMotorSpeeds(Low,High);
#endif
        previous=phase;lastLife=source.life;lastPosition=source.transform.position;
    }
    void StopFeedback()
    {
        Low=High=RequestedResistance=0;
        onFeedback.Invoke(0,0);onTriggerResistanceRequested.Invoke(0);
#if ENABLE_INPUT_SYSTEM
        if(device!=null&&device.added)device.ResetHaptics();
#endif
    }
    void OnApplicationFocus(bool value){focused=value;if(!value)StopFeedback();}
    void OnApplicationPause(bool value){if(value)StopFeedback();}
    void OnDisable(){StopFeedback();}
    void OnApplicationQuit(){StopFeedback();}
}
