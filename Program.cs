using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace RDP_Portal {
    static class Program {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            // One instance per installation folder: a copy in another folder can
            // run next to this one without fighting over the single-instance lock.
            var instanceKey = GetInstanceKey();
            var mutexName = @"Local\RDP-Portal-SingleInstance-" + instanceKey;
            var showEventName = @"Local\RDP-Portal-ShowWindow-" + instanceKey;

            using (var mutex = new Mutex(true, mutexName, out var createdNew)) {
                if (!createdNew) {
                    // Another instance is already running (possibly hidden in the tray).
                    // Ask it to show its window instead of starting a duplicate.
                    SignalExistingInstance(showEventName);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                using (var showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, showEventName)) {
                    var mainForm = new MainForm();

                    ThreadPool.RegisterWaitForSingleObject(
                        showEvent,
                        (state, timedOut) => {
                            if (state is MainForm form && !form.IsDisposed) {
                                try {
                                    form.BeginInvoke(new Action(form.ShowFromTray));
                                } catch (ObjectDisposedException) {
                                } catch (InvalidOperationException) {
                                }
                            }
                        },
                        mainForm,
                        Timeout.Infinite,
                        false);

                    try {
                        Application.Run(mainForm);
                    } finally {
                        try {
                            mutex.ReleaseMutex();
                        } catch (ApplicationException) {
                        }
                    }
                }
            }
        }

        private static string GetInstanceKey() {
            try {
                var location = System.Reflection.Assembly.GetExecutingAssembly().Location;
                if (string.IsNullOrEmpty(location)) {
                    location = Application.StartupPath;
                }
                using (var sha = SHA1.Create()) {
                    var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(location.ToLowerInvariant()));
                    return BitConverter.ToString(hash).Replace("-", "").Substring(0, 16);
                }
            } catch (Exception) {
                return "default";
            }
        }

        private static void SignalExistingInstance(string showEventName) {
            try {
                using (var showEvent = EventWaitHandle.OpenExisting(showEventName)) {
                    showEvent.Set();
                }
            } catch (WaitHandleCannotBeOpenedException) {
            } catch (UnauthorizedAccessException) {
            }
        }
    }
}
