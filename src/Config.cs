using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace RDP_Portal {
    public class Config {

        private static Config? _instance;
        public static string filename = "config.json";
        public static string rdpDir = "rdp-files";
        
        public static Config GetConfig() {
            if (!File.Exists(filename)) {
                File.AppendAllText(filename, "{}");
            }

            if (!Directory.Exists(rdpDir)) {
                Directory.CreateDirectory(rdpDir);
            }

            var json = File.ReadAllText(filename);
            
            _instance = JsonConvert.DeserializeObject<Config>(json);

            if (_instance == null) {
                throw new Exception("Cannot read config.json");
            }

            var changed = false;
            if (_instance.Profiles == null) {
                _instance.Profiles = new BindingList<Profile>();
                changed = true;
            }

            if (_instance.Credentials == null) {
                _instance.Credentials = new BindingList<SavedCredential>();
                changed = true;
            }

            if (changed) {
                _instance.Save();
            }

            return _instance;
        }

        public BindingList<Profile> Profiles { get; set; }

        public BindingList<SavedCredential> Credentials { get; set; } = new BindingList<SavedCredential>();

        public bool KeepOpening { get; set; } = true;

        public string Language { get; set; } = "";

        public SavedCredential? FindCredentialByUsername(string? username, string? preferredDomain = null) {
            if (string.IsNullOrWhiteSpace(username)) {
                return null;
            }

            var user = username.Trim();
            var matches = Credentials
                .Where(c => string.Equals((c.Username ?? "").Trim(), user, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matches.Count == 0) {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(preferredDomain)) {
                var domain = preferredDomain.Trim();
                var byDomain = matches.FirstOrDefault(c =>
                    string.Equals((c.Domain ?? "").Trim(), domain, StringComparison.OrdinalIgnoreCase));
                if (byDomain != null) {
                    return byDomain;
                }
            }

            return matches[0];
        }

        /**
         * Remember a working account combination so it can be reused and listed later.
         * Same user name + domain keeps only one entry (password is updated).
         */
        public void RememberCredential(string? username, string? password, string? domain) {
            username = (username ?? "").Trim();
            domain = (domain ?? "").Trim();
            password ??= "";

            if (username.Length == 0 && password.Length == 0) {
                return;
            }

            SavedCredential? existing = null;
            foreach (var credential in Credentials) {
                if (string.Equals((credential.Username ?? "").Trim(), username, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals((credential.Domain ?? "").Trim(), domain, StringComparison.OrdinalIgnoreCase)) {
                    existing = credential;
                    break;
                }
            }

            if (existing == null) {
                Credentials.Add(new SavedCredential {
                    Username = username,
                    Password = password,
                    Domain = domain,
                });
            } else {
                existing.Username = username;
                existing.Domain = domain;
                if (password.Length > 0) {
                    existing.Password = password;
                }
            }
        }

        public void RemoveCredential(SavedCredential credential) {
            Credentials.Remove(credential);
        }

        public void Save() {
            var json = JsonConvert.SerializeObject(this, Formatting.Indented);
            File.WriteAllText(filename, json);
        }
    }
}
