using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Kesco.App.Web.V4.Users
{
    /// <summary>
    /// Заглушка для поддержки старых приложений УДАЛИТЬ! когда таких приложений не останется
    /// </summary>
    public partial class user : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var uid = Request.QueryString["id"];
            if (string.IsNullOrEmpty(uid))
                Response.Redirect(Kesco.Lib.Web.Settings.Config.user_search, false);
            else
                Response.Redirect(Kesco.Lib.Web.Settings.Config.person_form + "?employeeid=" + uid, false);
        }
    }
}