using System;
using System.Runtime.InteropServices;

// Narrow native fallback for USB Sony DualSense/Edge speaker routing, not a driver installation.
public static class DualSenseUsbAudioInitializer
{
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    [StructLayout(LayoutKind.Sequential)]struct InterfaceData{public uint size;public Guid guid;public uint flags;public UIntPtr reserved;}
    [DllImport("hid.dll")]static extern void HidD_GetHidGuid(out Guid guid);
    [DllImport("setupapi.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern IntPtr SetupDiGetClassDevsW(ref Guid guid,IntPtr enumerator,IntPtr window,uint flags);
    [DllImport("setupapi.dll",SetLastError=true)]static extern bool SetupDiEnumDeviceInterfaces(IntPtr set,IntPtr device,ref Guid guid,uint index,ref InterfaceData data);
    [DllImport("setupapi.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern bool SetupDiGetDeviceInterfaceDetailW(IntPtr set,ref InterfaceData data,IntPtr detail,uint size,out uint required,IntPtr device);
    [DllImport("setupapi.dll")]static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern IntPtr CreateFileW(string path,uint access,uint share,IntPtr security,uint creation,uint flags,IntPtr template);
    [DllImport("kernel32.dll")]static extern bool CloseHandle(IntPtr handle);
    [DllImport("kernel32.dll",SetLastError=true)]static extern bool WriteFile(IntPtr handle,byte[] data,uint size,out uint written,IntPtr overlap);
    [DllImport("hid.dll")]static extern bool HidD_GetPreparsedData(IntPtr handle,out IntPtr data);
    [DllImport("hid.dll")]static extern bool HidD_FreePreparsedData(IntPtr data);
    [DllImport("hid.dll")]static extern int HidP_GetCaps(IntPtr data,IntPtr caps);
    [DllImport("hid.dll")]static extern bool HidD_SetOutputReport(IntPtr handle,byte[] report,uint length);
#endif
    public static bool EnableSpeaker(out string message)
    {
        message="USB Sony HID not found";
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        HidD_GetHidGuid(out Guid guid);IntPtr set=SetupDiGetClassDevsW(ref guid,IntPtr.Zero,IntPtr.Zero,18);
        if(set==new IntPtr(-1))return false;
        try
        {
            for(uint i=0;i<256;i++)
            {
                var data=new InterfaceData{size=(uint)Marshal.SizeOf(typeof(InterfaceData))};if(!SetupDiEnumDeviceInterfaces(set,IntPtr.Zero,ref guid,i,ref data))break;
                SetupDiGetDeviceInterfaceDetailW(set,ref data,IntPtr.Zero,0,out uint required,IntPtr.Zero);if(required<8||required>8192)continue;
                IntPtr detail=Marshal.AllocHGlobal((int)required);
                try
                {
                    Marshal.WriteInt32(detail,IntPtr.Size==8?8:6);
                    if(!SetupDiGetDeviceInterfaceDetailW(set,ref data,detail,required,out required,IntPtr.Zero))continue;
                    string path=Marshal.PtrToStringUni(IntPtr.Add(detail,4));string lower=(path??"").ToLowerInvariant();
                    if(!lower.Contains("vid_054c")||(!lower.Contains("pid_0ce6")&&!lower.Contains("pid_0df2")))continue;
                    IntPtr handle=CreateFileW(path,0xC0000000,3,IntPtr.Zero,3,0,IntPtr.Zero);
                    if(handle==new IntPtr(-1)){message="Sony USB HID busy ("+Marshal.GetLastWin32Error()+")";continue;}
                    try
                    {
                        if(!HidD_GetPreparsedData(handle,out IntPtr parsed))continue;
                        int outputSize=0,usage=0,page=0;IntPtr caps=Marshal.AllocHGlobal(64);
                        try{if(HidP_GetCaps(parsed,caps)>=0){usage=(ushort)Marshal.ReadInt16(caps,0);page=(ushort)Marshal.ReadInt16(caps,2);outputSize=(ushort)Marshal.ReadInt16(caps,6);}}
                        finally{Marshal.FreeHGlobal(caps);HidD_FreePreparsedData(parsed);}
                        message="Sony HID caps: page="+page+", usage="+usage+", output="+outputSize; if(page!=1||usage!=5||(outputSize!=48&&outputSize!=63&&outputSize!=64))continue;
                        var report=new byte[outputSize];report[0]=2;report[1]=0xA0;report[6]=0x49;report[8]=0x30;
                        bool sent=WriteFile(handle,report,(uint)report.Length,out uint written,IntPtr.Zero)&&written==report.Length;
                        if(!sent)sent=HidD_SetOutputReport(handle,report,(uint)report.Length);
                        message=sent?"USB speaker route enabled":"USB speaker route write failed";
                        if(sent)return true;
                    }
                    finally{CloseHandle(handle);}
                }
                finally{Marshal.FreeHGlobal(detail);}
            }
        }
        finally{SetupDiDestroyDeviceInfoList(set);}
#endif
        return false;
    }
}


