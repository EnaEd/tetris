using System.Runtime.InteropServices;

internal static class ConsoleWindowIcon
{
    private const int IconSize = 16;
    private const uint SetIconMessage = 0x0080;
    private static readonly nint SmallIcon = 0;
    private static readonly nint LargeIcon = 1;

    internal static void Set()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        nint windowHandle = NativeMethods.GetConsoleWindow();
        if (windowHandle == 0)
        {
            return;
        }

        byte[] andMask = Enumerable.Repeat((byte)0xFF, IconSize * IconSize / 8).ToArray();
        byte[] xorMask = new byte[IconSize * IconSize / 8];

        for (int y = 2; y < 10; y++)
        {
            for (int x = 5; x < 11; x++)
            {
                bool isBlock = y < 6 || (x >= 7 && x < 9);
                if (!isBlock)
                {
                    continue;
                }

                int byteIndex = y * (IconSize / 8) + x / 8;
                byte pixelMask = (byte)(1 << (7 - x % 8));
                andMask[byteIndex] &= (byte)~pixelMask;
                xorMask[byteIndex] |= pixelMask;
            }
        }

        nint iconHandle = NativeMethods.CreateIcon(0, IconSize, IconSize, 1, 1, andMask, xorMask);
        if (iconHandle == 0)
        {
            return;
        }

        NativeMethods.SendMessage(windowHandle, SetIconMessage, SmallIcon, iconHandle);
        NativeMethods.SendMessage(windowHandle, SetIconMessage, LargeIcon, iconHandle);
    }

    private static class NativeMethods
    {
        [DllImport("kernel32.dll", EntryPoint = "GetConsoleWindow")]
        internal static extern nint GetConsoleWindow();

        [DllImport("user32.dll", EntryPoint = "CreateIcon", SetLastError = true)]
        internal static extern nint CreateIcon(nint instanceHandle, int width, int height, byte planes,
            byte bitsPerPixel, [In] byte[] andMask, [In] byte[] xorMask);

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        internal static extern nint SendMessage(nint windowHandle, uint message, nint wParam, nint lParam);
    }
}