using System;
using System.Runtime.InteropServices;
using System.Text;

namespace RDP_Portal {
    /**
     * Writes the login into Windows Credential Manager as a generic credential
     * (target "TERMSRV/<host>"), which mstsc.exe automatically picks up when
     * connecting with "mstsc /v:<host>".
     *
     * This lets RDP Portal start a plain connection instead of opening an .rdp
     * file, avoiding the Windows "Unknown remote connection" security warning.
     */
    public static class CredentialStore {
        private const uint CRED_TYPE_GENERIC = 1;
        private const uint CRED_PERSIST_LOCAL_MACHINE = 2;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct CREDENTIAL {
            public uint Flags;
            public uint Type;
            public string TargetName;
            public string Comment;
            public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;
            public uint CredentialBlobSize;
            public IntPtr CredentialBlob;
            public uint Persist;
            public uint AttributeCount;
            public IntPtr Attributes;
            public string TargetAlias;
            public string UserName;
        }

        [DllImport("advapi32.dll", EntryPoint = "CredWriteW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredWrite(ref CREDENTIAL userCredential, uint flags);

        [DllImport("advapi32.dll", EntryPoint = "CredDeleteW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredDelete(string targetName, uint type, uint flags);

        public static string GetCredentialTarget(string? computer) {
            var host = (computer ?? "").Trim();
            if (host.Length == 0) {
                return "";
            }

            // Strip an explicit port (host:3389) for the TERMSRV target name.
            var colonIndex = host.LastIndexOf(':');
            if (colonIndex > 0 && host.IndexOf(':') == colonIndex) {
                if (int.TryParse(host.Substring(colonIndex + 1), out _)) {
                    host = host.Substring(0, colonIndex);
                }
            }

            return "TERMSRV/" + host;
        }

        public static bool SaveCredential(string? computer, string? username, string? password, string? domain) {
            var target = GetCredentialTarget(computer);
            if (target.Length == 0 || string.IsNullOrEmpty(password)) {
                return false;
            }

            var user = (username ?? "").Trim();
            var dom = (domain ?? "").Trim();
            if (user.Length > 0 && dom.Length > 0 && !user.Contains("\\") && !user.Contains("@")) {
                user = dom + "\\" + user;
            }

            var passwordBytes = Encoding.Unicode.GetBytes(password);
            var blobPtr = Marshal.AllocHGlobal(passwordBytes.Length);
            try {
                Marshal.Copy(passwordBytes, 0, blobPtr, passwordBytes.Length);

                var credential = new CREDENTIAL {
                    Flags = 0,
                    Type = CRED_TYPE_GENERIC,
                    TargetName = target,
                    Comment = "RDP Portal",
                    CredentialBlobSize = (uint)passwordBytes.Length,
                    CredentialBlob = blobPtr,
                    Persist = CRED_PERSIST_LOCAL_MACHINE,
                    AttributeCount = 0,
                    Attributes = IntPtr.Zero,
                    TargetAlias = null,
                    UserName = user,
                };

                return CredWrite(ref credential, 0);
            } catch (Exception) {
                return false;
            } finally {
                Marshal.FreeHGlobal(blobPtr);
            }
        }

        public static void DeleteCredential(string? computer) {
            var target = GetCredentialTarget(computer);
            if (target.Length == 0) {
                return;
            }
            try {
                CredDelete(target, CRED_TYPE_GENERIC, 0);
            } catch (Exception) {
                // Ignore: missing credential or access denied.
            }
        }
    }
}
