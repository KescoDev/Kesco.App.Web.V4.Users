using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Kesco.Lib.DALC;
using Kesco.Lib.Entities;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Controls.V4.Common;
using Kesco.Lib.Web.Settings;

namespace Kesco.App.Web.V4.Users
{
    /// <summary>
    /// Класс страницы 
    /// </summary>
    public partial class AddPhoto : EntityPage
    {        
        public int uId;     
        public string lblTitle = "";

        /// <summary>
        ///     Событие пред-загрузки страницы
        /// </summary>
        /// <param name="sender">Объект страницы</param>
        /// <param name="e">Аргументы</param>
        protected void Page_PreInit(object sender, EventArgs e)
        {
            lblTitle = Resx.GetString("Users_lblAddChangePhoto");
        }

        /// <summary>
        ///     Событие загрузки страницы
        /// </summary>
        /// <param name="sender">Объект страницы</param>
        /// <param name="e">Аргументы</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            tdAdditionalInfo.InnerHtml = "";
            Response.CacheControl = "no-cache";
            if (Request.QueryString["uId"] != null)
                uId = int.Parse(Request.QueryString["uId"]);

          
        }

        /// <summary>
        ///     Подготовка данных для отрисовки заголовка страницы(панели с кнопками)
        /// </summary>
        /// <returns></returns>
        protected string RenderHeader()
        {
            using (var w = new StringWriter())
            {
                var btnEdit = MenuButtons.Find(btn => btn.ID == "btnEdit");
                RemoveMenuButton(btnEdit);
                var btnReCheck = MenuButtons.Find(btn => btn.ID == "btnReCheck");
                RemoveMenuButton(btnReCheck);
                var btnRefresh = MenuButtons.Find(btn => btn.ID == "btnRefresh");
                RemoveMenuButton(btnRefresh);
                var btnApply = MenuButtons.Find(btn => btn.ID == "btnApply");
                btnApply.OnClick = "cmd('cmd', 'Presave');";
                var btnDelete = MenuButtons.Find(btn => btn.ID == "btnDelete");
                RemoveMenuButton(btnDelete);
                var btnSave = MenuButtons.Find(btn => btn.ID == "btnSave");
                RemoveMenuButton(btnSave);

                RenderButtons(w);

                return w.ToString();
            }
        }

        /// <summary>
        ///     Обработка клиентских команд
        /// </summary>
        /// <param name="cmd">Команды</param>
        /// <param name="param">Параметры</param>
        protected override void ProcessCommand(string cmd, NameValueCollection param)
        {
            switch (cmd)
            {
                case "Presave":
                    Presave();
                    break;
                case "Cancel":
                    JS.Write("users_addPhoto.close();");
                    break;
                default:
                    base.ProcessCommand(cmd, param);
                    break;
            }
        }


        private void Presave()
        {           
            if (uId == 0)
            {
                ShowMessage("Не указан код сотрудника. Невозможно добавить фотографию. Форма будет закрыта!",
                    "Сообщение",
                    Lib.BaseExtention.Enums.Controls.MessageStatus.Error, "", 401,201, "users_addPhoto.close();");
                
                return;
            }

            if (string.IsNullOrEmpty(efDate.Value))
            {
                ShowMessage("Не указана дата фотографирования.", "Сообщение");
                efDate.Focus();
                return;
            }

            JS.Write($"users_addPhoto.uploadFile('{Kesco.Lib.ConvertExtention.Convert.DateTime2Str(efDate.ValueDate.Value)}', {uId});");
        }


        public override string HelpUrl
        {
            get; set;
        }

        protected override void EntityInitialization(Entity copy = null)
        {
            efDate.IsRequired = true;
        }
    }
}
