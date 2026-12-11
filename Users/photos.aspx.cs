using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using Kesco.Lib.BaseExtention.Enums.Controls;
using Kesco.Lib.DALC;
using Kesco.Lib.Entities;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Controls.V4;
using Kesco.Lib.Web.Controls.V4.Common;
using Kesco.Lib.Web.Settings;
using Item = Kesco.Lib.Entities.Item;

namespace Kesco.App.Web.V4.Users
{
    /// <summary>
    /// Класс отображения фото сотрудника
    /// </summary>
	public partial class Photos : EntityPage
    {
        public int hImgWidth;
        public int hImgHeight;
        public int hCropWidth;
        public int hCropHeight;
        public int hCropX;
        public int hCropY;

        public new int id;
        public int phId;

        public string lblTitle = "";

        public enum avatarState
        {
            noAvatar = 0,
            hasAvatar = 1,
        }

        /// <summary>
        ///     Событие пред-загрузки страницы
        /// </summary>
        /// <param name="sender">Объект страницы</param>
        /// <param name="e">Аргументы</param>
        protected void Page_PreInit(object sender, EventArgs e)
        {
            lblTitle = Resx.GetString("Users_lblEmployeePhotos");

            if (Request.QueryString["id"] != null)
                id = int.Parse(Request.QueryString["id"]);

            if (Request.QueryString["phId"] != null)
                phId = int.Parse(Request.QueryString["phId"]);

            efFormat.Items.Add(new Item("Photo3x4Color", " 3x4"));
            efFormat.Items.Add(new Item("Photo45x6Color", " 4,5x6"));
            //efFormat.Items.Add(new Item("Photo2x3Color", " 2x3"));
            efFormat.Value = "Photo3x4Color";

            efColoring.Items.Add(new Item("0", " Цветная"));
            //coloring.Items.Add(new Item("1", " Черно-Белая"));
            efColoring.Value = "0";

            efCount.Value = "1";

            btnPreView.OnClick = $"users_photos.getPrintQuery('{ConfigurationManager.AppSettings["URI_report"]}','{id}', '{phId}', '{DateTime.Now.ToString("yyyyMMddHHmmss")}');";
            btnPreView.Text = Resx.GetString("Users_lblPreview");

            efCount.IsShowEditingStatus = false;
        }

        /// <summary>
        ///     Событие загрузки страницы
        /// </summary>
        /// <param name="sender">Объект страницы</param>
        /// <param name="e">Аргументы</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            

        }

        private void LoadPhotosData()
        {
            using (var w = new StringWriter())
            {
                RenderListOfPhotos(w);
                if (phId != 0)
                {
                    JS.Write("$('#photo').attr('src','photo.ashx?w=300&phId={0}');", phId);
                    JS.Write("$('#photo').show();");
                    JS.Write("$('#btnCrop').show();");
                    JS.Write("users_photos.phId = {0};", phId);
                }
                else
                {
                    JS.Write("$('#photo').hide();");
                }
                JS.Write("divListOfPhotos.innerHTML='{0}'", HttpUtility.JavaScriptStringEncode(w.ToString()));
            }

            efChanged.ChangedByID = null;
            var dt = DBManager.GetData(SQLQueries.SELECT_ФотографияСотрудникаПоКодуСотрудника, Config.DS_user, CommandType.Text,
                new Dictionary<string, object> { { "@КодСотрудника", id } });
            if (dt == null || dt.Rows.Count == 0)
                return;
            efChanged.SetChangeDateTime = Convert.ToDateTime(dt.Rows[0]["Изменено"].ToString());
            efChanged.ChangedByID = Convert.ToInt32(dt.Rows[0]["Изменил"].ToString());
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
                RemoveMenuButton(btnApply);
                var btnDelete = MenuButtons.Find(btn => btn.ID == "btnDelete");
                RemoveMenuButton(btnDelete);
                var btnSave = MenuButtons.Find(btn => btn.ID == "btnSave");
                RemoveMenuButton(btnSave);
                var btnCancel = MenuButtons.Find(btn => btn.ID == "btnCancel");
                RemoveMenuButton(btnCancel);

                if (IsEmployeesAdmin())
                {

                    var btnAdd = new Button
                    {
                        ID = "btnAdd",
                        V4Page = this,
                        Text = Resx.GetString("cmdAdd"),
                        Title = Resx.GetString("Users_lblAddPhoto"),
                        IconJQueryUI = ButtonIconsEnum.Add,
                        Width = 105,
                        OnClick = $"users_photos.photo_RecordsAdd('{HttpUtility.JavaScriptStringEncode(Resx.GetString("Users_lblAddingPhoto"))}', '{Page.ID}', '{id}', '{0}');"
                    };
                    AddMenuButton(btnAdd);
                }

                var btnPrintPass = new Button
                {
                    ID = "btnPrintPass",
                    V4Page = this,
                    Text = Resx.GetString("Users_lblPrintPropusk"),
                    Title = Resx.GetString("Users_lblPrintBadge"),
                    IconJQueryUI = ButtonIconsEnum.Print,
                    Width = 155,
                    Style = phId == 0 ? "display:none" : "",
                    OnClick = "Kesco.windowOpen('usercard.ashx?uId=" + id + "', null, null, 'btnPrintPass');"
                };
                AddMenuButton(btnPrintPass);

                var btnPrintPhoto = new Button
                {
                    ID = "btnPrintPhoto",
                    V4Page = this,
                    Text = Resx.GetString("Users_lblPrintPhotos"),
                    Title = Resx.GetString("Users_lblPrintEmplPhotos"),
                    IconJQueryUI = ButtonIconsEnum.Print,
                    Width = 165,
                    Style = phId == 0 ? "display:none" : "",
                    OnClick = $"users_photos.photo_Print('{HttpUtility.JavaScriptStringEncode(Resx.GetString("Users_lblPrintParam"))}', '{Page.ID}', '{id}');"
                };
                AddMenuButton(btnPrintPhoto);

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
                case "Crop":
                    Crop(param["ImgWidth"], param["ImgHeight"], param["CropWidth"], param["CropHeight"], param["CropX"], param["CropY"], param["phId"]);
                    break;
                case "DeleteCrop":
                    DeleteCrop();
                    break;

                case "CheckAvatar":
                    CheckAvatar();
                    break;
                case "RefreshPhotosData":
                    LoadPhotosData();
                    break;
                default:
                    base.ProcessCommand(cmd, param);
                    break;
            }
        }

        /// <summary>
        ///     Обновление мини фото
        /// </summary>
        private void RefreshPhotoMini()
        {
            var w = new StringWriter();
            RenderPhotoMini(w);
            JS.Write("if(document.getElementById('mini')) document.getElementById('mini').innerHTML={0};", HttpUtility.JavaScriptStringEncode(w.ToString(), true));
            JS.Write("users_photos.displayBtns(0);");
        }

        /// <summary>
        ///     Отрисовка мини фото
        /// </summary>
        protected void RenderPhotoMini(TextWriter w)
        {
            var redString = string.Empty;

            if (GetAvatarState(id) == avatarState.noAvatar && hasPhoto())
                redString = Resx.GetString("Users_lblNoMiniPhoto");

            if (redString.Length > 0)
                w.Write("<span id=\"avatarInfo\" style=\"color:red;\">{0}</span><br /><br />", redString);

            w.Write("<img title='{1}' id='photomini' src='{0}' width='128'/>", $"photo.ashx?w=128&id={id.ToString()}&mini=1&dt={DateTime.Now.ToString("yyyyMMddHHmmss")}", getAvatarChanged());
        }

        /// <summary>
        ///     Отрисовка таблицы списка фотографий
        /// </summary>
        protected void RenderListOfPhotos(TextWriter w)
        {
            if (id == 0)
                return;

            var dt = DBManager.GetData(SQLQueries.SELECT_ФотографииСотрудника, Config.DS_user, CommandType.Text, new Dictionary<string, object> { { "@id", id.ToString() } });
            try
            {
                if (dt.Rows.Count > 0)
                {
                    w.Write("<table width='100%' class='grid' style='border-collapse:collapse;'>");
                    w.Write("<tr class='gridHeader'>");
                    //if (IsEmployeesAdmin())
                    //    w.Write("<td width='1%'>&nbsp;</td>");

                    w.Write("<td width='1%'><nobr>{0}</nobr></td>", Resx.GetString("Users_lblCodePhoto"));

                    w.Write("<td width='99%'>{0}</td>", Resx.GetString("Users_lblDatePhoto"));
                    w.Write("</tr>");

                    var rowCounter = 0;
                    var toCrop = "";

                    foreach (DataRow r in dt.Rows)
                    {
                        if (phId == 0)
                        {
                            phId = (int)r["КодФотографииСотрудника"];
                        }

                        w.Write("<tr>");

                        if (rowCounter == 0)
                            toCrop = "users_photos.displayBtns(0); ";

                        rowCounter++;


                        //if (IsEmployeesAdmin())
                        //    w.Write($"<td><img src='/styles/edit.gif' border=0 onclick='users_photos.photo_RecordsAdd(\"{HttpUtility.JavaScriptStringEncode(Resx.GetString("Users_lblChangePhoto"))}\",\"{Page.ID}\",\"{id}\",\"{r["КодФотографииСотрудника"]}\");' style='cursor:pointer'></td>");

                        var str = $"document.all(\"photo\").src = \"photo.ashx?w={"300"}&phId={r["КодФотографииСотрудника"]}\"; document.all(\"photo\").style.width=\"\"; document.all(\"photo\").style.height=\"\"; document.all(\"photo\").style.display=\"block\"; users_photos.phId={r["КодФотографииСотрудника"]}; {toCrop}";
                        w.Write("<td align='center'><a style='cursor:pointer' onclick='{1}' onmouseover='this.style.textDecoration=\"underline\"; this.style.color=\"blue\";' onmouseout='this.style.textDecoration=\"none\"; this.style.color=\"black\";'>{0}</a></td>", r["КодФотографииСотрудника"], str);
                        w.Write("<td align='center'>{0}</td>", ((DateTime)r["ДатаФотографирования"]).ToString("dd.MM.yyyy"));

                        w.Write("</tr>");
                    }

                    w.Write("</table>");
                }
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Возвращает, кто  и когда изменил фото
        /// </summary>
        protected string getAvatarChanged()
        {
            if (id == 0)
                return string.Empty;

            var dt = DBManager.GetData(SQLQueries.SELECT_MiniФотографияСотрудника, Config.DS_user, CommandType.Text, new Dictionary<string, object> { { "@КодСотрудника", id } });

            try
            {
                if (dt == null || dt.Rows.Count <= 0)
                    return string.Empty;
                if (dt.Rows[0]["ФИО"] != DBNull.Value)
                {
                    return Resx.GetString("Users_lblChanged") + ": " + dt.Rows[0]["ФИО"] + " " + ((DateTime)dt.Rows[0]["Изменено"]).ToString("dd.MM.yyyy");
                }

                if (dt.Rows[0]["Изменено"] != DBNull.Value)
                    return Resx.GetString("Users_lblChanged") + ": #" + dt.Rows[0]["Изменил"] + " " + ((DateTime)dt.Rows[0]["Изменено"]).ToString("dd.MM.yyyy");

                return Resx.GetString("Users_lblChanged") + ": #" + dt.Rows[0]["Изменил"];

            }
            catch (SqlException sex)
            {
                throw new DetailedException(sex.Message, sex);
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Удаление мини-фото
        /// </summary>
        private void DeleteCrop()
        {
            try
            {
                DBManager.ExecuteNonQuery(SQLQueries.DELETE_MiniФотографияСотрудника, CommandType.Text, Config.DS_user, new Dictionary<string, object> { { "@КодСотрудника", id } });
            }
            catch (SqlException sex)
            {
                Logger.WriteEx(new DetailedException(sex.Message, sex));
                throw sex;
            }
            catch (Exception ex)
            {
                Logger.WriteEx(new DetailedException(ex.Message, ex));
                throw ex;
            }

            RefreshPhotoMini();
        }

        /// <summary>
        ///     Возвращает есть или нет мини-фото
        /// </summary>
		private void CheckAvatar()
        {
            JS.Write(GetAvatarState(id) == avatarState.noAvatar ? "has_miniPhoto = false;" : "has_miniPhoto = true;");
        }

        /// <summary>
        ///     Возвращает есть или нет мини-фото
        /// </summary>
        protected avatarState GetAvatarState(int userId)
        {
            var dt = DBManager.GetData(SQLQueries.SELECT_MiniФотографияСотрудникаПоКодуСотрудника, Config.DS_user, CommandType.Text, new Dictionary<string, object> { { "@КодСотрудника", userId.ToString() } });

            try
            {
                return dt != null && dt.Rows.Count > 0 ? avatarState.hasAvatar : avatarState.noAvatar;
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex);
            }
        }

        /// <summary>
        ///     Возвращает есть или нет фото
        /// </summary>
        protected bool hasPhoto()
        {
            var userId = id == 0 ? -1 : id;
            var dt = DBManager.GetData(SQLQueries.SELECT_ФотографияСотрудникаПоКодуСотрудника, Config.DS_user, CommandType.Text, new Dictionary<string, object> { { "@КодСотрудника", userId.ToString() } });

            try
            {
                return dt != null && dt.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex);
            }
        }

        /// <summary>
        ///    Создает мини-фото
        /// </summary>        
		private void Crop(string param1, string param2, string param3, string param4, string param5, string param6, string param7)
        {
            hImgWidth = Convert.ToInt32(Math.Round(double.Parse(param1.Replace(".", ","))));
            hImgHeight = Convert.ToInt32(Math.Round(double.Parse(param2.Replace(".", ","))));

            hCropWidth = Convert.ToInt32(Math.Round(double.Parse(param3.Replace(".", ","))));
            hCropHeight = Convert.ToInt32(Math.Round(double.Parse(param4.Replace(".", ","))));

            hCropX = Convert.ToInt32(Math.Round(double.Parse(param5.Replace(".", ","))));
            hCropY = Convert.ToInt32(Math.Round(double.Parse(param6.Replace(".", ","))));

            using (var img = Cropping(param7, hImgWidth, hImgHeight, hCropX, hCropY))
            {
                MemoryStream ms = new MemoryStream();
                img.Save(ms, ImageFormat.Jpeg);

                var photomini = new byte[ms.Length];

                ms.Position = 0;
                ms.Read(photomini, 0, (int)ms.Length);

                try
                {
                    SaveToBase(photomini);
                }
                catch (Exception ex)
                {
                    ShowMessage(ex.Message, Resx.GetString("alertError"), MessageStatus.Error);
                }

                RefreshPhotoMini();
            }
        }

        /// <summary>
        ///    Сохранение минифото в базу
        /// </summary>    
        private void SaveToBase(byte[] photomini)
        {
            try
            {
                var sqlParams = new Dictionary<string, object>
                {
                    {"@КодСотрудника", id},
                    {"@Фотография", photomini}
                };
                DBManager.ExecuteNonQuery(SQLQueries.SP_ThumbnailPhotos_InsUpd, CommandType.StoredProcedure, Config.DS_user, sqlParams);
            }
            catch (Exception ex)
            {
                Logger.WriteEx(new DetailedException(ex.Message, ex));
                throw ex;
            }
        }

        /// <summary>
        ///    Создает мини-фото
        /// </summary>        
        private Image Cropping(string photoID, int width, int height, int x, int y)
        {
            var sqlParams = new Dictionary<string, object>
            {
                {"@КодФотографииСотрудника", photoID}
            };

            var dt = DBManager.GetData(SQLQueries.SELECT_ФотографияСотрудникаПоКодуФото, Config.DS_user, CommandType.Text, sqlParams);
            var ms = new MemoryStream((byte[])dt.Rows[0]["Фотография"]);

            using (Image image = Image.FromStream(ms))
            {
                double rX = (image.Width / (double)width / 0.85);
                double rY = (image.Height / (double)height / 0.85);

                Bitmap src = new Bitmap(128, 128, PixelFormat.Format24bppRgb);

                src.SetResolution(300, 300);

                using (Graphics gfx = Graphics.FromImage(src))
                {
                    gfx.SmoothingMode = SmoothingMode.AntiAlias;
                    gfx.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gfx.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    gfx.DrawImage(image, new Rectangle(0, 0, 128, 128), (int)Math.Round(x * rX * 0.85), (int)Math.Round(y * rY * 0.85), (int)Math.Round(hCropWidth * rX * 0.85), (int)Math.Round(hCropHeight * rY * 0.85), GraphicsUnit.Pixel);

                    return src;
                }
            }
        }

        /// <summary>
        ///    Возвращает, является ли сотрудник админом сотрудников
        /// </summary>   
        private bool IsEmployeesAdmin()
        {
            var isAdmin = false;
            var sqlParams = new Dictionary<string, object> { { "@Id", id } };
            using (var dbReader = new DBReader(SQLQueries.SELECT_ID_ТекущиеРоли_Кадровик_АдминДоступа_СпециалистПоИнвентаризации, CommandType.Text, Config.DS_user, sqlParams))
            {
                if (!dbReader.HasRows)
                    return false;
                var colЯвляетсяАдминистраторомЛица = dbReader.GetOrdinal("ЯвляетсяАдминистраторомСотрудника");
                if (!dbReader.Read())
                    return false;
                if (!dbReader.IsDBNull(colЯвляетсяАдминистраторомЛица))
                    isAdmin = dbReader.GetBoolean(colЯвляетсяАдминистраторомЛица);
            }
            return isAdmin;
        }

        public override string HelpUrl
        {
            get; set;
        }
        protected override void EntityInitialization(Entity copy = null)
        {
            LoadPhotosData();
        }
    }
}