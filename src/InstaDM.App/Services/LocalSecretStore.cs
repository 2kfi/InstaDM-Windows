using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace InstaDM.App.Services;

/// <summary>
/// Stores one app-owned secret using Windows DPAPI with user scope.
/// The encrypted file stays under LocalApplicationData; plaintext never
/// enters the settings JSON file or application logs.
/// </summary>
public sealed class LocalSecretStore
{
    private const int CryptProtectUiForbidden = 0x1;
    private readonly string _filePath;

    public LocalSecretStore(string localAppDataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(localAppDataDirectory);
        Directory.CreateDirectory(localAppDataDirectory);
        _filePath = Path.Combine(localAppDataDirectory, "instagram-token.dpapi");
    }

    public void Save(string secret)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(secret);
        var plaintext = Encoding.UTF8.GetBytes(secret);
        var input = CreateBlob(plaintext);

        try
        {
            if (!CryptProtectData(
                    ref input, "InstaDM Instagram token", IntPtr.Zero, IntPtr.Zero,
                    IntPtr.Zero, CryptProtectUiForbidden, out var output))
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }

            try
            {
                var encrypted = new byte[output.Length];
                Marshal.Copy(output.Data, encrypted, 0, output.Length);
                var temporaryPath = _filePath + ".tmp";
                File.WriteAllBytes(temporaryPath, encrypted);
                File.Move(temporaryPath, _filePath, overwrite: true);
                CryptographicOperations.ZeroMemory(encrypted);
            }
            finally
            {
                ZeroAndFree(output.Data, output.Length, pointer => _ = LocalFree(pointer));
            }
        }
        finally
        {
            CryptographicOperations.ZeroMemory(plaintext);
            ZeroAndFree(input.Data, input.Length, pointer => Marshal.FreeHGlobal(pointer));
        }
    }

    public string? Read()
    {
        if (!File.Exists(_filePath))
        {
            return null;
        }

        var encrypted = File.ReadAllBytes(_filePath);
        var input = CreateBlob(encrypted);

        try
        {
            if (!CryptUnprotectData(
                    ref input, out var description, IntPtr.Zero, IntPtr.Zero,
                    IntPtr.Zero, CryptProtectUiForbidden, out var output))
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }

            try
            {
                var plaintext = new byte[output.Length];
                Marshal.Copy(output.Data, plaintext, 0, output.Length);
                try
                {
                    return Encoding.UTF8.GetString(plaintext);
                }
                finally
                {
                    CryptographicOperations.ZeroMemory(plaintext);
                }
            }
            finally
            {
                ZeroAndFree(output.Data, output.Length, pointer => _ = LocalFree(pointer));
                if (description != IntPtr.Zero)
                {
                    _ = LocalFree(description);
                }
            }
        }
        finally
        {
            CryptographicOperations.ZeroMemory(encrypted);
            ZeroAndFree(input.Data, input.Length, pointer => Marshal.FreeHGlobal(pointer));
        }
    }

    public void Clear()
    {
        foreach (var path in new[] { _filePath, _filePath + ".tmp" })
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    private static void ZeroAndFree(IntPtr pointer, int length, Action<IntPtr> free)
    {
        if (pointer == IntPtr.Zero)
        {
            return;
        }

        if (length > 0)
        {
            var zeroes = new byte[length];
            Marshal.Copy(zeroes, 0, pointer, length);
            CryptographicOperations.ZeroMemory(zeroes);
        }

        free(pointer);
    }

    private static DataBlob CreateBlob(byte[] bytes)
    {
        var pointer = Marshal.AllocHGlobal(bytes.Length);
        Marshal.Copy(bytes, 0, pointer, bytes.Length);
        return new DataBlob { Length = bytes.Length, Data = pointer };
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DataBlob
    {
        public int Length;
        public IntPtr Data;
    }

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CryptProtectData(
        ref DataBlob dataIn,
        string description,
        IntPtr optionalEntropy,
        IntPtr reserved,
        IntPtr prompt,
        int flags,
        out DataBlob dataOut);

    [DllImport("crypt32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CryptUnprotectData(
        ref DataBlob dataIn,
        out IntPtr description,
        IntPtr optionalEntropy,
        IntPtr reserved,
        IntPtr prompt,
        int flags,
        out DataBlob dataOut);

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("kernel32.dll")]
    private static extern IntPtr LocalFree(IntPtr memory);
}
