using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text.RegularExpressions;
using Kesco.Lib.BaseExtention;
using Kesco.Lib.BaseExtention.Enums.Controls;
using Kesco.Lib.BaseExtention.Enums.Corporate;
using Kesco.Lib.DALC;
using Kesco.Lib.Entities;
using Kesco.Lib.Entities.Corporate;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Controls.V4;
using Kesco.Lib.Web.Controls.V4.Common;
using Kesco.Lib.Web.Settings;
using Convert = Kesco.Lib.ConvertExtention.Convert;
using Role = Kesco.Lib.BaseExtention.Enums.Corporate.Role;

namespace Kesco.App.Web.V4.Users
{
	public partial class UserFilling : EntityPage
	{
		private string control
		{
			get; set;
		}
		private string callbackkey
		{
			get; set;
		}
		private bool multiReturn
		{
			get; set;
		}

		Employee Empl = null;
		private string UId
		{
			get; set;
		}
		protected EmployeeReplacement Replacement => (EmployeeReplacement)Entity;

		public override string HelpUrl
		{
			get; set;
		}
		protected void Page_Load(object sender, EventArgs e)
		{
			control = Request.QueryString["control"];
			callbackkey = Request.QueryString["callbackkey"];
			multiReturn = Request.QueryString["return"] == "2";
		}

		protected override void EntityFieldInit()
		{
			Title = "Замещение сотрудника";
			

			SetBind();

			base.EntityFieldInit();

			SetOriginalValue();
			SetHandlers();
			SetInitControls();

		}

		private void SetOriginalValue()
		{
			efDateFrom.OriginalValue = efDateFrom.Value;
			efDateTo.OriginalValue = efDateTo.Value;
			efVicarious.OriginalValue = efVicarious.Value;
			efDocument.OriginalValue = efDocument.Value;
			efDescription.OriginalValue = efDescription.Value;
		}

		private void SetBind()
		{
			efDateFrom.BindStringValue = Replacement.DateFromBind;
			efDateTo.BindStringValue = Replacement.DateToBind;
			efVicarious.BindStringValue = Replacement.VicariousIdBind;
			efDocument.BindStringValue = Replacement.DocumentIdBind;
			efDescription.BindStringValue = Replacement.DescriptionBind;
		}

		private void SetHandlers()
		{

		}

		private void SetInitControls()
		{
			efVicarious.Filter.Status.ValueStatus = ОграниченияПоСостояниюСотрудника.Работающие;

			efDateFrom.NextControl = "efDateTo";
			efDateTo.NextControl = "efEmployee";
			efVicarious.NextControl = "efDocument";
			efDocument.NextControl = "efDescription";

			efDateFrom.IsRequired = efDateTo.IsRequired = efVicarious.IsRequired = efDocument.IsRequired = efDescription.IsRequired = true;

			if (Replacement.IsNew && UId == "" || !Replacement.IsNew && Replacement.Unavailable)
			{
				RenderErrorForm();
				return;
			}

			if (!Replacement.IsNew)
			{
				efChanged.SetChangeDateTime = Replacement.Changed;
				efChanged.ChangedByID = Replacement.ChangedBy;
				efChanged.Flush();
			}

			RefreshSotrudnikInfo();
			efDateFrom.Focus();
		}

		protected override void EntityInitialization(Entity copy = null)
		{
			if (Entity == null)
				Entity = new EmployeeReplacement();
			UId = string.IsNullOrEmpty(Request.QueryString["uid"]) ? "" : Request.QueryString["uid"];
		}

		protected string RenderDocumentHeader()
		{
			using (var w = new StringWriter())
			{
				try
				{
					if (ReturnId.IsNullEmptyOrZero())
						SetMenuButtons();
					RenderButtons(w);
				}
				catch (Exception e)
				{
					var dex = new DetailedException(Resx.GetString("TTN_errFailedGenerateButtons") + ": " + e.Message,
					    e);
					Logger.WriteEx(dex);
					throw dex;
				}

				return w.ToString();
			}
		}

		protected override void ProcessCommand(string cmd, NameValueCollection param)
		{
			switch (cmd)
			{
				case "Apply":
					PreSaveData();
					break;
				case "Delete":
					Replacement.Delete(true);
					ReturnFromDialog("1");
					//V4DropWindow();
					break;
				default:
					base.ProcessCommand(cmd, param);
					break;
			}
		}

		private void PreSaveData()
		{
			if (string.IsNullOrEmpty(efDateFrom.Value))
			{
				ShowMessage("Не указан первый день отсутствия сотрудника!", "Сообщение", MessageStatus.Information, "efDateFrom_0");
				return;
			}

			if (string.IsNullOrEmpty(efDateTo.Value))
			{
				ShowMessage("Не указан день выхода сотрудника на работу!", "Сообщение", MessageStatus.Information, "efDateTo_0");
				return;
			}

			if (string.IsNullOrEmpty(efVicarious.Value))
			{
				ShowMessage("Не указан исполняющий обязанности!", "Сообщение", MessageStatus.Information, "efVicarious_0");
				return;
			}

			if (string.IsNullOrEmpty(efDocument.Value))
			{
				ShowMessage("Не указан документ-основание!", "Сообщение", MessageStatus.Information, "efDocument_0");
				return;
			}

			if (string.IsNullOrEmpty(efDescription.Value))
			{
				ShowMessage("Уточните основание замещения(заполните поле Примечание)!", "Сообщение", MessageStatus.Information, "efDescription_0");
				return;
			}

			if (Replacement.EmployeeId == Replacement.VicariousId)
			{
				ShowMessage("Сотрудник не может замещать сам себя!", "Сообщение", MessageStatus.Information, "efVicarious_0");
				return;
			}


			TimeSpan ts = Replacement.DateTo - Replacement.DateFrom;

			if (ts.Days < 1 || ts.Days > 30)
			{
				ShowMessage("Время замещения должно быть в диапазоне от 1 до 30 дней.", "Сообщение", MessageStatus.Information, "efDateTo_0");
				return;
			}

			if (Empl == null || Empl.Unavailable)
			{
				RenderErrorForm();
				return;
			}
						

			Replacement.Save(true);
			ReturnFromDialog("1");
			//V4DropWindow();

		}

		protected void ReturnFromDialog(string id)
		{
			JS.Write("var result = [];");
			JS.Write("result[result.length] = {{ value: '{0}', label:\"\"}};", id);
			JS.Write("returnMvcDialogResult(result, false, true,'{0}','{1}','{2}');", control, callbackkey, multiReturn);
		}

		private void SetMenuButtons()
		{
			var btnEdit = MenuButtons.Find(btn => btn.ID == "btnEdit");
			RemoveMenuButton(btnEdit);

			var btnSave = MenuButtons.Find(btn => btn.ID == "btnSave");
			RemoveMenuButton(btnSave);

			var btnApply = MenuButtons.Find(btn => btn.ID == "btnApply");
			btnApply.Title = "Сохранить данные формы";

			var btnRefresh = MenuButtons.Find(btn => btn.ID == "btnRefresh");
			var btnReCheck = MenuButtons.Find(btn => btn.ID == "btnReCheck");
			RemoveMenuButton(btnReCheck);

			if (!Replacement.IsNew)
			{

				var btnDelete = new Button
				{
					ID = "btnEquipment",
					V4Page = this,
					Text = "Удалить",
					Title = "Удалить замещение",
					IconJQueryUI = ButtonIconsEnum.Delete,
					OnClick = "user_filling.confirmDelete();"
				};
				InsertMenuButton(1, new Button[] { btnDelete });
			}
		}

		private void RefreshSotrudnikInfo()
		{
			StringWriter w = new StringWriter();
			RenderSotrudnikInfo(w);
			JS.Write("$('#divSotrudnik').html('{0}');", System.Web.HttpUtility.JavaScriptStringEncode(w.ToString()));
		}


		protected void RenderSotrudnikInfo(TextWriter w)
		{
			w.Write("Замещаемый сотрудник:");
			var _uid = "";
			if (string.IsNullOrEmpty(UId) && !Replacement.IsNew && !Replacement.Unavailable)
				_uid = Replacement.EmployeeId.ToString();
			else if (!string.IsNullOrEmpty(UId))
				_uid = UId;

			if (string.IsNullOrEmpty(_uid))
			{
				RenderErrorForm();
				return;
			}

			Empl = new Employee(_uid);

			if (Empl.Unavailable)
			{
				ShowMessage($"Сотрудник с кодом #{_uid} не найден или недоступен", "Сообщение", MessageStatus.Error, "", 301, 151, "v4_dropWindow();");
				return;
			}

			w.Write("&nbsp;");
			RenderLinkPerson(w, "linkEmplId", Empl);

			if (Empl.PersonEmployeeId.HasValue)
			{
				efDocument.Filter.PersonIDs.Clear();
				efDocument.Filter.PersonIDs.Add(Empl.PersonEmployeeId.Value.ToString());
			}

			if (Replacement.IsNew && !string.IsNullOrEmpty(UId))
				Replacement.EmployeeId = System.Convert.ToInt32(UId);
		}

		private void RenderErrorForm()
		{
			ShowMessage($"Неверно переданы параметры.{Environment.NewLine}Работа формы невозможна!{Environment.NewLine}Форма будет закрыта!", "Сообщение", MessageStatus.Error, "", 301, 151, "v4_dropWindow();");
		}
	}
}