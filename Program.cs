using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Data.Ef;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<SalesDbContext>());
            using (var db = new SalesDbContext())
            {
                db.Database.Initialize(force: true);
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var ctx = new Data.Ef.SalesDbContext())
            {
                var auth = new Services.AuthService(ctx);
                auth.EnsureAdminUser();
                using (var login = new Forms.LoginForm(auth))
                {
                    if (login.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        Application.Run(new Form1());
                    }
                }
            }
        }
    }
}
