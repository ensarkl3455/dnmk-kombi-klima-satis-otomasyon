using System;
using System.Windows.Forms;
using DnmkSatisOtomasyon.Forms;
using DnmkSatisOtomasyon.Models;

namespace DnmkSatisOtomasyon
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                SessionUser loggedInUser = null;
                bool openAdminPanel = false;

                using (var loginForm = new GirisForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK || loginForm.LoggedInUser == null)
                    {
                        break;
                    }
                    loggedInUser = loginForm.LoggedInUser;
                    openAdminPanel = loginForm.OpenAdminMode;
                }

                bool switchAccount = false;
                if (openAdminPanel && loggedInUser.IsAdmin)
                {
                    while (true)
                    {
                        bool goStore = false;
                        using (var adminForm = new AdminAnaForm(loggedInUser))
                        {
                            adminForm.ShowDialog();
                            switchAccount = adminForm.LogoutRequested;
                            goStore = adminForm.SwitchToStoreRequested;
                        }

                        if (!goStore) break;

                        bool backToAdmin = false;
                        using (var storeForm = new MusteriAnaForm(loggedInUser, true))
                        {
                            storeForm.ShowDialog();
                            switchAccount = storeForm.LogoutRequested;
                            backToAdmin = storeForm.ReturnToAdminRequested;
                        }

                        if (!backToAdmin) break;
                    }
                }
                else
                {
                    using (var storeForm = new MusteriAnaForm(loggedInUser, false))
                    {
                        storeForm.ShowDialog();
                        switchAccount = storeForm.LogoutRequested;
                    }
                }

                if (!switchAccount)
                {
                    break;
                }
            }
        }
    }
}
