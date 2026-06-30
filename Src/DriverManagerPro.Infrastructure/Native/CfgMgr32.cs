using System;
using System.Runtime.InteropServices;

namespace DriverManagerPro.Infrastructure.Native
{
    public static class CfgMgr32
    {
        public const uint DN_DISABLEABLE = 0x00002000;
        public const uint DN_REMOVABLE = 0x00004000;
        public const uint DN_STARTED = 0x00000008;

        [DllImport("cfgmgr32.dll", SetLastError = true)]
        public static extern int CM_Get_Device_Status(
            out uint status,
            out uint problemNumber,
            uint devInst,
            uint flags);

        [DllImport("cfgmgr32.dll", SetLastError = true)]
        public static extern int CM_Locate_DevNodeW(
            out uint devInst,
            string deviceId,
            uint flags);

        [DllImport("cfgmgr32.dll", SetLastError = true)]
        public static extern int CM_Enable_DevNode(
            uint devInst,
            uint flags);

        [DllImport("cfgmgr32.dll", SetLastError = true)]
        public static extern int CM_Disable_DevNode(
            uint devInst,
            uint flags);

        [DllImport("cfgmgr32.dll", SetLastError = true)]
        public static extern int CM_Reenable_DevNode(
            uint devInst,
            uint flags);
    }
}
