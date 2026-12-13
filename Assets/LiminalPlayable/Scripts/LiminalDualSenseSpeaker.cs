using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;
#endif

// Separate USB audio endpoint. Never changes the OS default device or sends PCM to haptic channels.
public sealed class LiminalDualSenseSpeaker : MonoBehaviour
{
    public bool speakerEnabled=true;
    [Range(0,.5f)]public float volume=.22f;
    public bool Ready {get;private set;}
    public string Status {get;private set;}="Waiting for USB DualSense";
    public string DeviceName {get;private set;}="";
    public int SubmittedSounds {get;private set;}
    float retry;
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    const int Rate=48000;
    IntPtr output;
    struct Pending {public IntPtr header,data;}
    readonly List<Pending> pending=new List<Pending>();
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct Caps
    {public ushort manufacturer,product;public uint version;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string name;public uint formats;public ushort channels,reserved;public uint support;}
    [StructLayout(LayoutKind.Sequential,Pack=2)]struct Format
    {public ushort tag,channels;public uint rate,bytesPerSecond;public ushort blockAlign,bits,extra;}
    [StructLayout(LayoutKind.Sequential)]struct Header
    {public IntPtr data;public uint length,recorded;public UIntPtr user;public uint flags,loops;public IntPtr next;public UIntPtr reserved;}
    [DllImport("winmm.dll")]static extern uint waveOutGetNumDevs();
    [DllImport("winmm.dll",CharSet=CharSet.Unicode)]static extern uint waveOutGetDevCapsW(UIntPtr id,out Caps caps,uint size);
    [DllImport("winmm.dll")]static extern uint waveOutOpen(out IntPtr handle,uint device,ref Format format,IntPtr callback,IntPtr instance,uint flags);
    [DllImport("winmm.dll")]static extern uint waveOutPrepareHeader(IntPtr handle,IntPtr header,uint size);
    [DllImport("winmm.dll")]static extern uint waveOutUnprepareHeader(IntPtr handle,IntPtr header,uint size);
    [DllImport("winmm.dll")]static extern uint waveOutWrite(IntPtr handle,IntPtr header,uint size);
    [DllImport("winmm.dll")]static extern uint waveOutReset(IntPtr handle);
    [DllImport("winmm.dll")]static extern uint waveOutClose(IntPtr handle);
#if ENABLE_INPUT_SYSTEM
    // USB HID common report: only speaker volume and audio routing are marked valid.
    // Layout/valid bits verified against Sony's hid-playstation protocol implementation.
    [StructLayout(LayoutKind.Explicit,Size=72)]struct SpeakerCommand:IInputDeviceCommandInfo
    {
        [FieldOffset(0)]public InputDeviceCommand command;
        [FieldOffset(8)]public byte report;
        [FieldOffset(9)]public byte flags0;
        [FieldOffset(10)]public byte flags1;
        [FieldOffset(14)]public byte speakerVolume;
        [FieldOffset(16)]public byte routing;
        public FourCC typeStatic {get{return new FourCC('H','I','D','O');}}
    }
    [Serializable]class HidCaps {public int outputReportSize;}
#endif
#endif
    public static string[] ListOutputs()
    {
        var names=new List<string>();
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        for(uint i=0;i<waveOutGetNumDevs();i++)if(waveOutGetDevCapsW((UIntPtr)i,out Caps caps,(uint)Marshal.SizeOf(typeof(Caps)))==0)names.Add(caps.name);
#endif
        return names.ToArray();
    }
    public bool TryConnect()
    {
        if(!speakerEnabled)return false;
#if (UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN) && ENABLE_INPUT_SYSTEM
        if(Ready)return true;
        var pad=Gamepad.current as DualSenseGamepadHID;

        int reportSize=0;try{if(pad!=null)reportSize=JsonUtility.FromJson<HidCaps>(pad.description.capabilities).outputReportSize;}catch{}
        bool nativeRoute=false;
        if(pad==null||(reportSize!=48&&reportSize!=63&&reportSize!=64)){nativeRoute=DualSenseUsbAudioInitializer.EnableSpeaker(out string reason);if(!nativeRoute){Status=reason;return false;}}
        uint selected=uint.MaxValue;
        for(uint i=0;i<waveOutGetNumDevs();i++)
        {
            if(waveOutGetDevCapsW((UIntPtr)i,out Caps caps,(uint)Marshal.SizeOf(typeof(Caps)))!=0)continue;
            string name=(caps.name??"").ToLowerInvariant();if(name.Contains("dualsense")||name.Contains("wireless controller")){selected=i;DeviceName=caps.name;break;}
        }
        if(selected==uint.MaxValue){Status="Controller USB audio endpoint not found";return false;}
        var format=new Format{tag=1,channels=2,rate=Rate,bytesPerSecond=Rate*4,blockAlign=4,bits=16,extra=0};
        uint result=waveOutOpen(out output,selected,ref format,IntPtr.Zero,IntPtr.Zero,0);
        if(result!=0){Status="Audio endpoint open failed: "+result;output=IntPtr.Zero;return false;}
        var command=new SpeakerCommand{command=new InputDeviceCommand(new FourCC('H','I','D','O'),8+reportSize),report=2,flags0=0xA0,speakerVolume=0x49,routing=0x30};
        long routed=nativeRoute?0:pad.ExecuteCommand(ref command);
        if(routed<0&&DualSenseUsbAudioInitializer.EnableSpeaker(out string fallback))routed=0;
        if(routed<0){waveOutClose(output);output=IntPtr.Zero;Status="Speaker routing busy; will retry";return false;}
        Ready=true;Status="USB speaker ready: "+DeviceName;return true;
#else
        Status="Separate speaker output requires Windows + USB + Input System";return false;
#endif
    }
    public bool TryPlay(AudioClip clip,float gain,float pitch=1,bool allowUnfocusedTest=false)
    {
        if(!speakerEnabled||!clip||(!Application.isFocused&&!allowUnfocusedTest))return false;
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        if(!Ready&&!TryConnect())return false;
        Collect();if(pending.Count>=4)return false;
        try
        {
            var source=new float[clip.samples*clip.channels];if(!clip.GetData(source,0))return false;
            int frames=Mathf.Max(1,Mathf.RoundToInt(clip.length*Rate/Mathf.Max(.5f,pitch)));var pcm=new short[frames*2];
            float level=Mathf.Clamp(gain*volume,0,.35f);
            for(int i=0;i<frames;i++)
            {
                float index=i*clip.frequency*pitch/Rate;int a=Mathf.Min(clip.samples-1,(int)index),b=Mathf.Min(clip.samples-1,a+1);float value=0;
                for(int c=0;c<clip.channels;c++)value+=Mathf.Lerp(source[a*clip.channels+c],source[b*clip.channels+c],index-a);
                short sample=(short)(Mathf.Clamp(value/clip.channels*level,-.35f,.35f)*32767);pcm[i*2]=sample;pcm[i*2+1]=sample;
            }
            var item=new Pending{data=Marshal.AllocHGlobal(pcm.Length*2),header=Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Header)))};Marshal.Copy(pcm,0,item.data,pcm.Length);
            Marshal.StructureToPtr(new Header{data=item.data,length=(uint)(pcm.Length*2)},item.header,false);
            uint size=(uint)Marshal.SizeOf(typeof(Header));uint prepared=waveOutPrepareHeader(output,item.header,size);
            if(prepared!=0){Marshal.FreeHGlobal(item.data);Marshal.FreeHGlobal(item.header);Status="Audio prepare failed: "+prepared;return false;}
            uint written=waveOutWrite(output,item.header,size);
            if(written!=0){waveOutUnprepareHeader(output,item.header,size);Marshal.FreeHGlobal(item.data);Marshal.FreeHGlobal(item.header);Close();Status="Audio write failed: "+written;return false;}
            pending.Add(item);SubmittedSounds++;return true;
        }
        catch(Exception e){Close();Status="Speaker unavailable: "+e.GetType().Name;return false;}
#else
        return false;
#endif
    }
    void Update()
    {
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        Collect();
#endif
        if(!Ready&&speakerEnabled&&Time.unscaledTime>retry){retry=Time.unscaledTime+3;TryConnect();}
    }
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    void Collect()
    {
        uint size=(uint)Marshal.SizeOf(typeof(Header));
        for(int i=pending.Count-1;i>=0;i--){var item=pending[i];var h=Marshal.PtrToStructure<Header>(item.header);if((h.flags&1)==0)continue;if(waveOutUnprepareHeader(output,item.header,size)!=0)continue;Marshal.FreeHGlobal(item.header);Marshal.FreeHGlobal(item.data);pending.RemoveAt(i);}
    }
#endif
    public void Close()
    {
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        if(output!=IntPtr.Zero){waveOutReset(output);foreach(var item in pending){waveOutUnprepareHeader(output,item.header,(uint)Marshal.SizeOf(typeof(Header)));Marshal.FreeHGlobal(item.header);Marshal.FreeHGlobal(item.data);}pending.Clear();waveOutClose(output);output=IntPtr.Zero;}
#endif
        Ready=false;
    }
    public void TestTone(bool allowUnfocused=false)
    {
        var clip=AudioClip.Create("Controller_speaker_test",6615,1,22050,false);var data=new float[6615];for(int i=0;i<data.Length;i++){float t=i/22050f;data[i]=Mathf.Sin(2*Mathf.PI*660*t)*.35f*Mathf.Sin(Mathf.PI*i/data.Length);}clip.SetData(data,0);bool ok=TryPlay(clip,.8f,1,allowUnfocused);Debug.Log(ok?"Controller test sound submitted. Confirm by listening to the built-in speaker.":Status);Destroy(clip,1);
    }
    void OnApplicationFocus(bool focus){if(!focus)Close();}
    void OnDisable(){Close();}
    void OnDestroy(){Close();}
}

