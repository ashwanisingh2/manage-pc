using System;
using System.Runtime.InteropServices;

namespace DriverManagerPro.Infrastructure.Native
{
    public static class SrClient
    {
        public const int BEGIN_SYSTEM_CHANGE = 100;
        public const int END_SYSTEM_CHANGE = 101;

        public const int APPLICATION_INSTALL = 0;
        public const int APPLICATION_UNINSTALL = 1;
        public const int DEVICE_DRIVER_INSTALL = 10;
        public const int MODIFY_SETTINGS = 12;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct RESTOREPOINTINFOW
        {
            public int dwEventType;
            public int dwRestorePointType;
            public long llSequenceNumber;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string szDescription;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct STATEMGRSTATUS
        {
            public int nStatus;
            public long llSequenceNumber;
        }

        [DllImport("srclient.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SRSetRestorePointW(ref RESTOREPOINTINFOW pRestorePtSpec, out STATEMGRSTATUS pStatus);
    }
}
