using System;
using Newtonsoft.Json;

namespace RDP_Portal {
    public class SavedCredential {
        public string Username { get; set; } = "";
        public string EncryptedPassword { get; set; } = "";
        public string Domain { get; set; } = "";

        [JsonIgnore]
        public string Password {
            get {
                if (string.IsNullOrEmpty(EncryptedPassword)) {
                    return "";
                }
                try {
                    return EncryptedPassword.Decrypt();
                } catch {
                    return "";
                }
            }
            set => EncryptedPassword = (value ?? "").Encrypt();
        }

        [JsonIgnore]
        public string DisplayName {
            get {
                var user = Username ?? "";
                var domain = Domain ?? "";
                if (domain.Length > 0) {
                    user = domain + "\\" + user;
                }
                return user.Length == 0 ? "(no user name)" : user;
            }
        }
    }

    /**
     * Dropdown item for the password combo box.
     * The list only shows a mask plus the account, never the password itself.
     */
    public class PasswordChoice {
        public SavedCredential Credential { get; }

        public PasswordChoice(SavedCredential credential) {
            Credential = credential;
        }

        public string Password => Credential.Password;

        public override string ToString() {
            var length = Math.Max(6, Math.Min(12, Credential.Password.Length));
            return new string('●', length) + "  (" + Credential.DisplayName + ")";
        }
    }
}
