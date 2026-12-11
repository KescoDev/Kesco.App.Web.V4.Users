using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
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
using Kesco.Lib.Web.SignalR;
using Convert = Kesco.Lib.ConvertExtention.Convert;
using Role = Kesco.Lib.BaseExtention.Enums.Corporate.Role;

namespace Kesco.App.Web.V4.Users
{
	/// <summary>
	/// Класс страницы 
	/// </summary>
	public partial class UserExtFields : EntityPage
	{
		public string AreaRegistration = "&nbsp;";

		protected Employee employee;
		public string ReportServer = ConfigurationManager.AppSettings["URI_report"];
		public override string HelpUrl
		{
			get; set;
		}

		/// <summary>
		///     Инициализация контролов
		/// </summary>
		protected override void EntityFieldInit()
		{
			efStatus.DataItems = new Dictionary<string, object>
	    {
		{"0", Resx.GetString("Users_fldWorks")}, // работает
                {"1", Resx.GetString("Users_fldDecreeHoliday")}, // длительно отсутствует
                {"2", Resx.GetString("Users_fldGuestPersonal")}, // гость персональный
                {"3", Resx.GetString("Users_fldFired")}, // уволен
                {"4", Resx.GetString("Users_fldGuestCardGuest")}, // гость по гостевой карточке
                {"5", Resx.GetString("Users_fldOutsider")}, // арендатор
		{"6", Resx.GetString("Users_fldOutsiderGuest")} // посторонний (бывш.арендатор или гость)
            };

			//0-работает; 1-длительно отсутствует; 2-гость персональный; 3-уволен; 4-гость по гостевой карточке; 5-арендатор; 6-посторонний (бывш.арендатор или гость)

			efLang.DataItems = new Dictionary<string, object>
	    {
		{"ru", "ru"},
		{"en", "en"},
		{"fr", "fr"},
		{"de", "de"}
	    };

			efAreaRegistrationLink.Title = Resx.GetString("Users_lblOpenDossierOfIndividuals");
			efAreaRegistrationLink.Text =
			    Resx.GetString("Users_ntfNoCountryOfRegistration"); // У физ.лица не указана страна регистрации

			efBirthDateLink.Title = Resx.GetString("Users_lblOpenDossierOfIndividuals");
			efBirthDateLink.Text = Resx.GetString("Users_ntfNoBirthDate"); // У физ.лица не указана дата рождения

			efINNLink.Title = Resx.GetString("Users_lblOpenDossierOfIndividuals"); // У физ.лица не указан ИНН
			efINNLink.Text = Resx.GetString("Users_ntfNoINN");

			btnUnLock.Visible = (CurrentUser.HasRole((int)Role.Дежурный_инженер) || CurrentUser.HasRole((int)Role.Сотрудник_службы_поддержки_пользователей)) && (employee != null && !employee.Unavailable && employee.HasAccount_);


			base.EntityFieldInit();
		}

		private void RefreshUserStatus()
		{
			if (employee == null || employee.Unavailable)
				return;
			if (employee.LoadedExternalProperties.ContainsKey(Employee.CacheKey_UserStatus))
				employee.LoadedExternalProperties.Remove(Employee.CacheKey_UserStatus);

			if (employee != null && !employee.Unavailable && employee.HasAccount_)
			{
				using (var w = new StringWriter())
				{
					var ntfs = new List<Notification>();
					if (employee.IsAccountLocked.HasValue && employee.IsAccountLocked.Value == 1)
						ntfs.Add(new Notification()
						{
							Status = NtfStatus.Recommended,
							Message = "учетная запись заблокирована",
							DashSpace = false,
							SizeIsNtf = false
						});

					if (employee.AccountExpires.HasValue)
					{
						ntfs.Add(new Notification()
						{
							Status = (employee.AccountExpires.Value > DateTime.UtcNow ? NtfStatus.Information : NtfStatus.Recommended),
							Message = "действует до: " + ToClientLocalTime(employee.AccountExpires.Value).ToString("dd.MM.yy HH:mm:ss"),
							DashSpace = false,
							SizeIsNtf = false
						});
					}

					if (employee.PwdLastSet.HasValue)
					{
						ntfs.Add(new Notification()
						{
							Status = NtfStatus.Information,
							Message = "пароль был изменён" + ": " + ToClientLocalTime(employee.PwdLastSet.Value).ToString("dd.MM.yy HH:mm:ss"),
							DashSpace = false,
							SizeIsNtf = false
						});

					}

					if (employee.PwdExpiries.HasValue)
					{
						ntfs.Add(new Notification()
						{
							Status = (employee.PwdExpiries.Value > DateTime.UtcNow ? NtfStatus.Information : NtfStatus.Recommended),
							Message = "срок действия пароля " + (employee.PwdExpiries.Value > DateTime.UtcNow ? "истекает" : "истек") + ": " + ToClientLocalTime(employee.PwdExpiries.Value).ToString("dd.MM.yy HH:mm:ss"),
							DashSpace = false,
							SizeIsNtf = false
						});

					}



					if (ntfs.Count > 0)
					{
						RenderNtf(w, ntfs);
						JS.Write("$('#divUserStatus').html('{0}');", System.Web.HttpUtility.JavaScriptStringEncode(w.ToString()));
					}
					else
					{
						JS.Write("$('#divUserStatus').html('');");
					}
				}
			}
			else
				JS.Write("$('#divUserStatus').html('');");
		}

		public override void ActionAfterSignalRConnected()
		{
			KescoHub.SendMessage(new SignalMessage
			{
				PageId = IDPage,
				ItemId = ItemId.ToString(),
				ItemName = ItemName,
				IsV4Script = true,
				Message = "<js>cmd(\"cmd\", \"RefreshUserStatus\");</js>"
			}, SignaRReceiveClientsMessageEnum.Self);
		}

		protected override void EntityInitialization(Entity copy = null)
		{
			if (!V4IsPostBack)
			{
				if (string.IsNullOrEmpty(id) || id == "0")
					return;

				if (Entity == null)
				{
					employee = new Employee(id);
					Entity = employee;
					efChanged.ChangedByID = null;
				}
				else
				{
					employee = Entity as Employee;
				}
			}

			if (!id.IsNullEmptyOrZero() && OriginalEntity == null)
				OriginalEntity = new Employee(id);

			SetBinders();

			DisplayAccountDisabled();
		}

		private void SetBinders()
		{
			efRusLName.BinderValue = employee.LastNameBind.Value;
			efRusFName.BinderValue = employee.FirstNameBind.Value;
			efRusMName.BinderValue = employee.MiddleNameBind.Value;

			efEnLName.BinderValue = employee.LastNameEnBind.Value;
			efEnFName.BinderValue = employee.FirstNameEnBind.Value;
			efEnMName.BinderValue = employee.MiddleNameEnBind.Value;

			efStatus.BinderValue = employee.StatusBind.Value;
			efGuid.BinderValue = employee.GuidBind.Value;
			efAccountDisabled.BinderValue = employee.AccountDisabledBind.Value;
			efLogin.BinderValue = employee.LoginBind.Value;
			efDisplayName.BinderValue = employee.DisplayNameBind.Value;
			efEMail.BinderValue = employee.EmailBind.Value;
			efLang.BinderValue = employee.LanguageBind.Value;
			efPersonalFolder.BinderValue = employee.PersonalFolderBind.Value;
			efOrganization.BinderValue = employee.OrganizationIdBind.Value;
			efNotes.BinderValue = employee.NotesBind.Value;

			efRusLName.BindStringValue = employee.LastNameBind;
			efRusFName.BindStringValue = employee.FirstNameBind;
			efRusMName.BindStringValue = employee.MiddleNameBind;
			efEnLName.BindStringValue = employee.LastNameEnBind;
			efEnFName.BindStringValue = employee.FirstNameEnBind;
			efEnMName.BindStringValue = employee.MiddleNameEnBind;
			efStatus.BindStringValue = employee.StatusBind;
			efGuid.BindStringValue = employee.GuidBind;
			efAccountDisabled.BindStringValue = employee.AccountDisabledBind;
			efLogin.BindStringValue = employee.LoginBind;
			efDisplayName.BindStringValue = employee.DisplayNameBind;
			efEMail.BindStringValue = employee.EmailBind;
			efLang.BindStringValue = employee.LanguageBind;
			efPersonalFolder.BindStringValue = employee.PersonalFolderBind;
			efOrganization.BindStringValue = employee.OrganizationIdBind;
			efNotes.BindStringValue = employee.NotesBind;

			efRusLName.OriginalValue = ((Employee)OriginalEntity).LastName;
			efRusLName.OriginalValue = ((Employee)OriginalEntity).LastName;
			efRusFName.OriginalValue = ((Employee)OriginalEntity).FirstName;
			efRusMName.OriginalValue = ((Employee)OriginalEntity).MiddleName;
			efEnLName.OriginalValue = ((Employee)OriginalEntity).LastNameEn;
			efEnFName.OriginalValue = ((Employee)OriginalEntity).FirstNameEn;
			efEnMName.OriginalValue = ((Employee)OriginalEntity).MiddleNameEn;
			efStatus.OriginalValue = ((Employee)OriginalEntity).Status.ToString();
			efGuid.OriginalValue = ((Employee)OriginalEntity).Guid.ToString();
			efAccountDisabled.OriginalValue = ((Employee)OriginalEntity).AccountDisabled.ToString();
			efLogin.OriginalValue = ((Employee)OriginalEntity).Login;
			efDisplayName.OriginalValue = ((Employee)OriginalEntity).DisplayName;
			efEMail.OriginalValue = ((Employee)OriginalEntity).Email;
			efLang.OriginalValue = ((Employee)OriginalEntity).Language;
			efPersonalFolder.OriginalValue = ((Employee)OriginalEntity).PersonalFolder;
			efOrganization.OriginalValue = ((Employee)OriginalEntity).OrganizationId.ToString();
			efNotes.OriginalValue = ((Employee)OriginalEntity).Notes;
		}

		/// <summary>
		///     Bind контролов
		/// </summary>
		private void BindFields()
		{
			var empl = new Employee(id);

			if (empl == null || empl.Unavailable)
				return;
			var path = empl.ADSIAccountPath(CurrentUser);

			if (!string.IsNullOrEmpty(path))
			{
				var regex = new Regex("(OU=.+?(,|$))", RegexOptions.IgnoreCase);
				var matches = regex.Matches(path);
				var adsiPath = matches.Cast<object>().Aggregate("", (current, m) => current + m);
				if (adsiPath.Right(1) == ",")
					adsiPath = adsiPath.Left(adsiPath.Length - 1);
				efPath.Value = adsiPath;
			}
			else
				efPath.Value = "";

			CheckFields();

			efChanged.SetChangeDateTime = employee.Changed;
			efChanged.ChangedByID = employee.ChangedBy;
			efChanged.Flush();
		}

		/// <summary>
		///     Формирует основной функционал страницы: подписи, меню, заголовок, title
		/// </summary>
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

		/// <summary>
		///     Инициализация/создание кнопок меню
		/// </summary>
		private void SetMenuButtons()
		{
			var btnEdit = MenuButtons.Find(btn => btn.ID == "btnEdit");
			if (btnEdit != null) RemoveMenuButton(btnEdit);

			var btnSave = MenuButtons.Find(btn => btn.ID == "btnSave");
			if (btnSave != null) RemoveMenuButton(btnSave);

			var btnApply = MenuButtons.Find(btn => btn.ID == "btnApply");
			btnApply.Title = "Сохранить данные формы";

			var btnRefresh = MenuButtons.Find(btn => btn.ID == "btnRefresh");
			var btnReCheck = MenuButtons.Find(btn => btn.ID == "btnReCheck");
			if (btnReCheck != null) RemoveMenuButton(btnReCheck);

			var btnEquipment = new Button
			{
				ID = "btnEquipment",
				V4Page = this,
				Text = Resx.GetString("Users_lblEquipment"),
				Title = Resx.GetString("Users_cmdEquipmentDesription"),
				IconJQueryUI = ButtonIconsEnum.Wrench,
				OnClick = string.Format("window.open('{0}&Id={1}&DT={2}','UserEquipment_{1}');",
				ReportServer + "?/INVENTORY/Receipt&rc:parameters=false&rs:ClearSession=true",
				id,
				DateTime.UtcNow.ToString("yyyyMMddHHmmss")
			    )
			};


			var btnPhoto = new Button
			{
				ID = "btnPhoto",
				V4Page = this,
				Text = Resx.GetString("Users_lblPhoto"),
				Title = Resx.GetString("Users_cmdPhotoDescription"),
				IconJQueryUI = ButtonIconsEnum.Person,
				OnClick = string.Format("Kesco.windowOpen('{0}','UserPhoto_{1}', null, 'btnPhoto');",
				Config.user_photos + "?Id=" + id, id)
			};


			InsertMenuButton(1, new Button[] { btnEquipment, btnPhoto });


		}

		/// <summary>
		///     Событие загрузки страницы
		/// </summary>
		/// <param name="sender">Объект страницы</param>
		/// <param name="e">Аргументы</param>
		protected void Page_Load(object sender, EventArgs e)
		{
			Response.CacheControl = "no-cache";

			if (Entity != null)
				BindFields();

			// ToDo: Связь с 1С пока не реализована
			//if (Request.QueryString["buh1s"] != null)
			//{
			//    row1s.Visible = true;

			//    if (Request.QueryString["1s"] != null)
			//    {
			//        Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_Пользователи(int.Parse(Request.QueryString["buh1s"]), int.Parse(Request.QueryString["1s"]));
			//        Response.Redirect("http://ok.htm?id=" + Request.QueryString["1s"], true);
			//    }
			//}
			//Title = Kesco.Web.jScripts.ReadQueryParameter(Request, "title");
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
				case "RefreshUserStatus":
					RefreshUserStatus();
					break;
				case "ShowItem":
					ShowMessage(string.Format(
						"Логин: ControlValue: <b>{0}</b>, EntityValue: <b>{1}</b> <br> Организация: ControlValue: <b>{2}</b>, EntityValue: <b>{3}</b>",
						efLogin, employee.Login, efOrganization, employee.OrganizationId.ToString()), "Info",
					    MessageStatus.Information, "", 400, 100);
					break;
				//case "Save":
				//    st = true;
				//    if (Entity.IsModified)
				//    {
				//        st = SaveData();
				//    }
				//    if (st) V4DropWindow();
				//    break;
				case "Apply":
					if (Entity.IsModified)
					{
						SaveEntity();
					}
					break;
				case "ReCheck":
					if (Entity.IsModified)
						CheckFields();
					break;
				case "UnLock":
					var sqlParams = new Dictionary<string, object>
		    {
			{"@КодСотрудника", id}
		    };

					try
					{
						DBManager.ExecuteNonQuery(SQLQueries.SP_UserUnlock, CommandType.StoredProcedure, Config.DS_user, sqlParams);
					}
					catch (Exception ex)
					{
						ShowMessage(ex.Message, "Error", MessageStatus.Error);
					}

					RefreshUserStatus();
					break;
				default:
					base.ProcessCommand(cmd, param);
					break;
			}
		}

		/// <summary>
		///     Проверка полей формы
		/// </summary>
		private void CheckFields()
		{
			efRegLName.IsShowEditingStatus = false;
			efRegFName.IsShowEditingStatus = false;
			efRegMName.IsShowEditingStatus = false;

			if (employee.IsGroupWork)
			{
				JS.Write("$(\"#divInfoEnPanelLbl\").css(\"white-space\",\"nowrap\");");
				HideCtrl("divInfoRegPanel");
				HideCtrl("PersonInfoErrorPanel");
				HideCtrl("AreaRegistrationPanel");
				HideCtrl("BirthDatePanel");
				HideCtrl("INNPanel");
				return;
			}

			var sqlParams = new Dictionary<string, object> { { "@КодСотрудника", id } };
			var dt = DBManager.GetData(SQLQueries.SELECT_ДанныеСотрудникаИзЛиц, Config.DS_document, CommandType.Text,
			    sqlParams);
			if (dt == null || dt.Rows.Count == 0)
			{
				if (employee != null && !employee.IsGroupWork && employee.Status != (int)СостоянияСотрудника.Уволен )
					DisplayCtrl("PersonInfoErrorPanel"); // Данные сотрудника не синхронизированы с физ. лицом
				HideCtrl("AreaRegistrationPanel");
				HideCtrl("BirthDatePanel");
				HideCtrl("INNPanel");
			}
			else
			{
				efRegLName.Value = dt.Rows[0]["Фамилия"].ToString();
				efRegFName.Value = dt.Rows[0]["Имя"].ToString();
				efRegMName.Value = dt.Rows[0]["Отчество"].ToString();

				HideCtrl("PersonInfoErrorPanel");
				DisplayCtrl("AreaRegistrationPanel");
				DisplayCtrl("BirthDatePanel");
				if (dt.Rows[0]["ЕстьРеквизиты"].ToString().Equals("1"))
				{
					JS.Write("$('#divErrNoRequzit').html('{0}');", "&nbsp;");
					JS.Write("$('#divErrFIO').html('&nbsp;');");
					JS.Write("$('#divErrFIOEn').html('&nbsp;');");
					if (!dt.Rows[0]["ФамилияЛат"].ToString().ToLower().Equals(employee.LastNameEn.ToLower()))
					{
						JS.Write("$('#divErrFIOEn').html('{0}');", Resx.GetString("Users_msgDoesNotMatchPerson"));
						DisplayCtrl("divErrFIO");
						DisplayCtrl("divErrFIOEn");
					}
					else
					{
						HideCtrl("divErrFIO");
						HideCtrl("divErrFIOEn");
					}

					JS.Write("$('#divErrFIO2').html('&nbsp;');");
					JS.Write("$('#divErrFIOEn2').html('&nbsp;');");
					if (!dt.Rows[0]["ИмяЛат"].ToString().ToLower().Equals(employee.FirstNameEn.ToLower()))
					{
						JS.Write("$('#divErrFIOEn2').html('{0}');", Resx.GetString("Users_msgDoesNotMatchPerson"));

						DisplayCtrl("divErrFIO2");
						DisplayCtrl("divErrFIOEn2");
					}
					else
					{
						HideCtrl("divErrFIO2");
						HideCtrl("divErrFIOEn2");
					}

					JS.Write("$('#divErrFIO3').html('&nbsp;');");
					JS.Write("$('#divErrFIOEn3').html('&nbsp;');");
					if (!dt.Rows[0]["ОтчествоЛат"].ToString().ToLower().Equals(employee.MiddleNameEn.ToLower()))
					{
						JS.Write("$('#divErrFIOEn3').html('{0}');", Resx.GetString("Users_msgDoesNotMatchPerson"));

						DisplayCtrl("divErrFIO3");
						DisplayCtrl("divErrFIOEn3");
					}
					else
					{
						HideCtrl("divErrFIO3");
						HideCtrl("divErrFIOEn3");
					}
				}
				else
				{
					JS.Write("$('#divErrNoRequzit').html('{0}');", Resx.GetString("Users_msgNoValidDetails"));
				}

				if (dt.Rows[0]["Территория"].Equals(DBNull.Value))
				{
					HideCtrl("efAreaRegistration");
					DisplayCtrl("efAreaRegistrationLink");
					efAreaRegistrationLink.OnClick = string.Format(
					    "Kesco.windowOpen('{0}?id={1}','user_{1}', null, 'efAreaRegistrationLink');",
					    Config.person_form, dt.Rows[0]["КодЛица"]);
				}
				else
				{
					HideCtrl("efAreaRegistrationLink");
					DisplayCtrl("efAreaRegistration");
					efAreaRegistration.Value = dt.Rows[0]["Территория"].ToString();
					AreaRegistration = string.Format(Resx.GetString("Users_lblCountry") + " '{0}'",
					    dt.Rows[0]["Территория"]);
				}

				if (dt.Rows[0]["ДатаРождения"].Equals(DBNull.Value))
				{
					HideCtrl("efBirthDate");
					DisplayCtrl("efBirthDateLink");
					efBirthDateLink.OnClick = string.Format(
					    "Kesco.windowOpen('{0}?id={1}','user_{1}', null, 'efBirthDateLink');",
					    Config.person_form, dt.Rows[0]["КодЛица"]);
				}
				else
				{
					HideCtrl("efBirthDateLink");
					DisplayCtrl("efBirthDate");
					efBirthDate.Value = ((DateTime)dt.Rows[0]["ДатаРождения"]).ToString("dd.MM.yyyy");
				}

				if (dt.Rows[0]["Формат"].ToString().Equals("1"))
				{
					DisplayCtrl("INNPanel");
					if (dt.Rows[0]["ИНН"].ToString() == "")
					{
						HideCtrl("efINN");
						DisplayCtrl("efINNLink");
						efINNLink.OnClick = string.Format(
						    "Kesco.windowOpen('{0}?id={1}','user_{1}', null, 'efINNLink');",
						    Config.person_form, dt.Rows[0]["КодЛица"]);
					}
					else
					{
						HideCtrl("efINNLink");
						DisplayCtrl("efINN");
						efINN.Value = dt.Rows[0]["ИНН"].ToString();
					}
				}
				else
				{
					HideCtrl("INNPanel");
				}
			}
		}

		/// <summary>
		///     Кнопка: Сохранить
		/// </summary>
		private bool SaveData()
		{
			if (string.IsNullOrEmpty(id) || id == "0")
				return false;

			var sc = new Dictionary<string, object>();
			Update(sc);

			if (sc.Count > 0)
			{
				var wi = WindowsIdentity.GetCurrent();
				var wp = new WindowsPrincipal(wi);

				if (wp.IsInRole(@"EURO\Domain Admins") || wp.IsInRole("TEST\\Programists"))
				{
					if (Validation())
					{
						var sqlParams = new Dictionary<string, object> { { "@КодСотрудника", id } };
						var inx = 1;
						var sql = new StringBuilder();

						sql.AppendLine("UPDATE Сотрудники");
						sql.AppendLine("SET ");

						foreach (KeyValuePair<string, object> entry in sc)
						{
							sql.AppendLine($"{entry.Key} = @{entry.Key}");
							if (inx < sc.Count) sql.Append(", ");
							inx++;

							sqlParams.Add($"@{entry.Key}", entry.Value);
						}

						sql.AppendLine("WHERE КодСотрудника = @КодСотрудника");
						DBManager.ExecuteNonQuery(sql.ToString(), CommandType.Text, Config.DS_user, sqlParams);
						return true;
					}

					return false;
				}

				if (CurrentUser.HasRole((int)Role.Кадровик) &&
				    efStatus.OriginalValue != employee.Status.ToString())
				{
					if (sc.Count > 1)
					{
						ShowMessage("Вы можете менять только состояние сотрудника",
						    Resx.GetString("errDoisserWarrning"), MessageStatus.Error);
						return false;
					}

					var sqlParams = new Dictionary<string, object> { { "@КодСотрудника", id }, { "@Состояние", efStatus.Value } };

					try
					{
						DBManager.ExecuteNonQuery(SQLQueries.UPDATE_СотрудникСостояние, CommandType.Text,
						    Config.DS_user, sqlParams);
					}
					catch (Exception e)
					{
						ShowMessage(e.Message, Resx.GetString("errDoisserWarrning"), MessageStatus.Error);
						Logger.WriteEx(new DetailedException("Ошибка изменения состояния сотрудника", e));
						return false;
					}
				}
				else
				{
					ShowMessage(Resx.GetString("msgNoAccess"), Resx.GetString("errDoisserWarrning"),
					    MessageStatus.Error);
					return false;
				}
			}

			return true;
		}

		/// <summary>
		///     Валидация контролов
		/// </summary>
		/// <returns></returns>
		private bool Validation()
		{
			if (!efAccountDisabled.Checked)
			{

				if (efRusLName.Value.Trim().Length > 0 && efEnLName.Value.Trim().Length == 0)
				{
					// Не заполнено поле Last Name.
					ShowMessage(Resx.GetString("Users_msgNoLastName"), Resx.GetString("errDoisserWarrning"),
					    MessageStatus.Error);
					efEnLName.Focus();
					return false;
				}

				if (efRusFName.Value.Trim().Length > 0 && efEnFName.Value.Trim().Length == 0)
				{
					// Не заполнено поле First Name.
					ShowMessage(Resx.GetString("Users_msgNoFirstName"), Resx.GetString("errDoisserWarrning"),
					    MessageStatus.Error);
					efEnFName.Focus();
					return false;
				}

				//if (efRusMName.Value.Trim().Length > 0 && efEnMName.Value.Trim().Length == 0)
				//{
				//	// Не заполнено поле Middle Name.
				//	ShowMessage(Resx.GetString("Users_msgNoMiddleName"), Resx.GetString("errDoisserWarrning"),
				//	    MessageStatus.Error);
				//	efEnMName.Focus();
				//	return false;
				//}
			}

			return true;
		}


		protected override bool SaveEntity()
		{
			if (!SaveData())
				return false;
			RefreshPage();
			return true;
		}

		/// <summary>
		///     Подготовка скрипта обновления
		/// </summary>
		/// <param name="sc"></param>
		private void Update(Dictionary<string, object> sc)
		{
			var oldEmployee = new Employee(id);

			if (efRusLName.Value != oldEmployee.LastName) sc.Add("Фамилия", efRusLName.Value ?? "");
			if (efRusFName.Value != oldEmployee.FirstName) sc.Add("Имя", efRusFName.Value ?? "");
			if (efRusMName.Value != oldEmployee.MiddleName) sc.Add("Отчество", efRusMName.Value ?? "");

			if (efEnLName.Value != oldEmployee.LastNameEn) sc.Add("LastName", efEnLName.Value ?? "");
			if (efEnFName.Value != oldEmployee.FirstNameEn) sc.Add("FirstName", efEnFName.Value ?? "");
			if (efEnMName.Value != oldEmployee.MiddleNameEn) sc.Add("MiddleName", efEnMName.Value ?? "");

			if (efOrganization.Value != oldEmployee.OrganizationId.ToString()) sc.Add("КодЛицаЗаказчика", string.IsNullOrEmpty(efOrganization.Value) ? null : (object)efOrganization.ValueInt);
			if (efStatus.Value != oldEmployee.Status.ToString()) sc.Add("Состояние", string.IsNullOrEmpty(efStatus.Value) ? null : (object)efStatus.ValueInt);
			if (efLogin.Value != oldEmployee.Login) sc.Add("Login", efLogin.Value ?? "");


			if (!string.IsNullOrEmpty(efLogin.Value))
			{

				if (efAccountDisabled.Checked != (oldEmployee.AccountDisabled == 1))
					sc.Add("AccountDisabled", efAccountDisabled.Checked ? (byte)1 : (byte)0);
			}
			else
			{
				if (employee.HasAccount_)
				{
					if (efAccountDisabled.Checked != (oldEmployee.AccountDisabled == 1))
						sc.Add("AccountDisabled", efAccountDisabled.Checked ? (byte)1 : (byte)0);
				}
			}


			if (efDisplayName.Value != oldEmployee.DisplayName) sc.Add("DisplayName", efDisplayName.Value ?? "");
			if (efPersonalFolder.Value != oldEmployee.PersonalFolder) sc.Add("ЛичнаяПапка", efPersonalFolder.Value ?? "");
			if (efLang.Value != oldEmployee.Language) sc.Add("Язык", efLang.Value ?? "");
			if (efNotes.Value != oldEmployee.Notes) sc.Add("Примечания", efNotes.Value ?? "");

		}

		/// <summary>
		///     Обработка события изменения логина
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		protected void efLogin_OnChanged(object sender, ProperyChangedEventArgs e)
		{
			//if (e.NewValue == "")
			//{
			//    efAccountDisabled.Checked = true;
			//}

			DisplayAccountDisabled(true);

		}

		private void DisplayAccountDisabled(bool focus = false)
		{
			if (string.IsNullOrEmpty(employee.Login) && !employee.HasAccount_)
				JS.Write("$('.loginEmpty').hide();");
			else
			{
				JS.Write("$('.loginEmpty').show();");
				if (focus)
					JS.Write("setTimeout(function(){$('#efAccountDisabled_0').focus();},100);");
			}

		}

		/// <summary>
		///     Транслитерация
		/// </summary>
		/// <param name="word"></param>
		/// <returns></returns>
		private string TransLit(string word)
		{
			var sqlParams = new Dictionary<string, object> { { "@word", word } };
			return DBManager.ExecuteScalar("SELECT dbo.fn_TransLit(@word)", CommandType.Text, Config.DS_user, sqlParams)
			    .ToString();
		}

		/// <summary>
		///     Событие изменения фамилии
		/// </summary>
		/// <param name="sender">Объект</param>
		/// <param name="e">Аргументы</param>
		protected void efRusLName_OnChanged(object sender, ProperyChangedEventArgs e)
		{
			if (e.NewValue != "")
			{
				efEnLName.OnChanged(new ProperyChangedEventArgs(efEnLName.Value, TransLit(e.NewValue), efEnLName.OriginalValue));
				efEnLName.Value = TransLit(e.NewValue);
				efEnLName.Flush();
				CheckFields();
			}
		}

		/// <summary>
		///     Событие изменения именни
		/// </summary>
		/// <param name="sender">Объект</param>
		/// <param name="e">Аргументы</param>
		protected void efRusFName_OnChanged(object sender, ProperyChangedEventArgs e)
		{
			if (e.NewValue != "")
			{
				efEnFName.OnChanged(new ProperyChangedEventArgs(efEnFName.Value, TransLit(e.NewValue), efEnFName.OriginalValue));
				efEnFName.Value = TransLit(e.NewValue);
				efEnFName.Flush();
				CheckFields();
			}
		}

		/// <summary>
		///     Событие изменения отчества
		/// </summary>
		/// <param name="sender">Объект</param>
		/// <param name="e">Аргументы</param>
		protected void efRusMName_OnChanged(object sender, ProperyChangedEventArgs e)
		{
			if (e.NewValue != "")
			{
				efEnMName.OnChanged(new ProperyChangedEventArgs(efEnMName.Value, TransLit(e.NewValue), efEnMName.OriginalValue));
				efEnMName.Value = TransLit(e.NewValue);
				efEnMName.Flush();
				CheckFields();
			}
		}

		protected void efStatus_OnChanged(object sender, ProperyChangedEventArgs e)
		{
		}

		protected void efOrganization_OnChanged(object sender, ProperyChangedEventArgs e)
		{
		}

		protected void efLang_OnChanged(object sender, ProperyChangedEventArgs e)
		{
		}
	}
}