using System;
using System.Collections.Generic;
using System.Data;
using Kesco.Lib.BaseExtention.Enums.Controls;
using Kesco.Lib.DALC;
using Kesco.Lib.Entities;
using Kesco.Lib.Web.Controls.V4.Common;
using Kesco.Lib.Web.Settings;

namespace Kesco.App.Web.V4.Users
{
    public partial class PhotoList : EntityPage
    {
        protected void RenderPhotoList(System.IO.TextWriter w)
        {
            try
            {
                var sqlParams = new Dictionary<string, object>();
                var dt = DBManager.GetData(string.Format(SQLQueries.SELECT_ФотографииСотрудников), Config.DS_user, CommandType.Text, sqlParams);

                if (dt != null && dt.Rows.Count == 0)
                    w.Write($"{Resx.GetString("Users_msgMiniPhotosNotFound")}!.");

                w.Write("<table class='grid'>");
                w.Write("<tr class='gridHeader'>");
                w.Write("<td>&nbsp;</td>");
                w.Write($"<td>{Resx.GetString("Users_lblMiniPhoto")}</td>");
                w.Write($"<td>{Resx.GetString("Inv_lblEmployee")}</td>");
                w.Write($"<td width='100%'>{Resx.GetString("Inv_lblCompany")}</td>");
                w.Write("</tr>");
                foreach (DataRow row in dt.Rows)
                {
                    w.Write("<tr>");
                    w.Write("<td noWrap>");
                    w.Write($"<a href='photos.aspx?id={row["КодСотрудника"]}' target='_blank' title='{Resx.GetString("Users_cmdPhotoDescription")}'><img src='/styles/edit.gif' border=0/></a>");
                    if (row["ЕстьФото"].Equals(1))
                    {
                        w.Write($@"<a href='javascript:void(0);' onclick=""if (document.all('img_{row["КодСотрудника"]}'))");
                        w.Write("{");
                        w.Write("var now = new Date(); document.all('img_{0}').src ='photo.ashx?mini=1&id={0}&dt=' + now.getTime();", row["КодСотрудника"]);
                        w.Write(@";}""");
                        w.Write(@" title='{0}'><img src='/styles/refresh.gif' border=0/></a> ", Resx.GetString("cmdReload"));
                    }

                    w.Write("</td>");
                    w.Write("<td>");
                    if (row["ЕстьФото"].Equals(1))
                        w.Write("<img src='photo.ashx?mini=1&id={0}' id='img_{0}' name='img_{0}'/>", row[0]);
                    else
                        w.Write($"<font color=red>{Resx.GetString("Users_msgNoMiniPhoto")}</font>");

                    w.Write("</td>");
                    w.Write("<td noWrap>");

                    var htmlId = Guid.NewGuid().ToString();
                    RenderLinkPerson(w, htmlId, row["КодСотрудника"].ToString(), row["Сотрудник"].ToString(), CallerTypeEnum.Employee);

                    w.Write("</td>");
                    w.Write("<td>");

                    htmlId = Guid.NewGuid().ToString();
                    RenderLinkPerson(w, htmlId, row["КодЛицаЗаказчика"].ToString(), row["Кличка"].ToString(), CallerTypeEnum.Person);

                    w.Write("</td>");
                    w.Write("</tr>");

                }
                w.Write("</table>");
            }
            catch (Exception ex)
            {
                // Ошибка формирования списка мини-фото
                Lib.Log.Logger.WriteEx(new Lib.Log.DetailedException(Resx.GetString("Users_msgErrorCreateMiniPhoto"), ex));
                throw ex;
            }

        }

        public override string HelpUrl
        {
            get; set;
        }
        protected override void EntityInitialization(Entity copy = null)
        {
        }
    }
}
