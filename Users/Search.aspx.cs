using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using Kesco.Lib.BaseExtention;
using Kesco.Lib.BaseExtention.Enums.Controls;
using Kesco.Lib.Entities;
using Kesco.Lib.Entities.Corporate;
using Kesco.Lib.Web.Controls.V4;
using Kesco.Lib.Web.Controls.V4.Common;
using Kesco.Lib.Web.Controls.V4.TreeView;
using Kesco.Lib.Web.Settings;
using Kesco.Lib.Web.Settings.Parameters;

namespace Kesco.App.Web.V4.Users
{
	/// <summary>
	///     Класс формы Locations
	/// </summary>
	public partial class Search : EntityPage
	{
		const string paramName_Sub = "UserSubOrganisations";
		protected int? LocationId;
		private string SearchText
		{
			get; set;
		}
		private string SelectedId
		{
			get; set;
		}
		private bool FirstLoad { get; set; } = true;
		private int? UserState
		{
			get; set;
		}
		private Dictionary<int, string> EmplListChoice
		{
			get; set;
		}
		static byte[] uSep = { 0x1f };
		static byte[] rSep = { 0x1e };

		private AppParamsManager parametersManager = null;
		private string UserSubOrganisations = "0";

		private string SelectedEmployees
		{
			get
			{
				var ret = "";
				if (EmplListChoice.Count == 0)
					return "";

				foreach (var kvp in EmplListChoice)
				{
					if (ret.Length > 0)
						ret += Encoding.ASCII.GetString(rSep);
					ret += kvp.Key + Encoding.ASCII.GetString(uSep) + kvp.Value;
				}

				return ret;

			}
		}

		/// <summary>
		///     Конструктор по умолчанию
		/// </summary>
		public Search()
		{
			HelpUrl = "hlp/help.htm?id=1";
		}

		public override string HelpUrl
		{
			get; set;
		}

		/// <summary>
		///     Свойство указывающее, что у пользователя есть права на обновление
		/// </summary>
		public bool HasUpdate
		{
			get; set;
		}

		/// <summary>
		///     Событие пред-загрузки страницы
		/// </summary>
		/// <param name="sender">Объект страницы</param>
		/// <param name="e">Аргументы</param>
		protected void Page_PreInit(object sender, EventArgs e)
		{
			EmplListChoice = new Dictionary<int, string>();

			ReturnId = string.IsNullOrEmpty(Request.QueryString["return"]) ? "" : Request.QueryString["return"];
			SearchText = string.IsNullOrEmpty(Request.QueryString["search"]) ? "" : Request.QueryString["search"].Trim();
			SelectedId = string.IsNullOrEmpty(Request.QueryString["selectedid"]) ? "" : Request.QueryString["selectedid"].Trim();
			var userState = string.IsNullOrEmpty(Request.QueryString["userstate"]) ? "" : Request.QueryString["userstate"].Trim();

			if (ReturnId == "2")
			{
				JS.Write("$('#divSelected').css('display','block');");
			}

			if (userState != "")
			{
				var userStateInt = 0;
				int.TryParse(userState, out userStateInt);
				UserState = userStateInt > 0 ? userStateInt : (int?)null;
			}

			tvUsers.SetJsonData("UserData.ashx");

			tvUsers.DbSourceSettings = new TreeViewDbSourceSettings
			{
				TableName = "vwДолжности",
				ViewName = "vwДолжности",
				ConnectionString = Config.DS_user,
				PkField = "КодДолжности",
				NameField = "Должность",
				RootName = Resx.GetString("Users_lblOrganizations")
			};

			tvUsers.IsLoadData = true;
			tvUsers.LoadData = LoadTreeViewData;

			tvUsers.IsSaveState = true;
			tvUsers.ParamName = "UsersTreeState";
			tvUsers.ClId = ClId;

			tvUsers.NodeName = Resx.GetString("Users_lblOrganizations");

			tvUsers.ContextMenuAdd = false;
			tvUsers.ContextMenuRename = false;
			tvUsers.ContextMenuDelete = false;
			tvUsers.IsDeleteDefaultFilter = false;

			tvUsers.IsOrderMenu = false;
			tvUsers.IsSearchMenu = false;
			tvUsers.ShowFilterOptions = false;
			tvUsers.Resizable = true;
			tvUsers.AddContentVisible = false;
			tvUsers.IsAllowReturn = false;
			tvUsers.IsDraggable = false;

			IsSilverLight = false;

		}

		/// <summary>
		///     Событие загрузки страницы
		/// </summary>
		/// <param name="sender">Объект страницы</param>
		/// <param name="e">Аргументы</param>
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!V4IsPostBack)
			{
				SetMenuButtons();
			}

			if (ReturnId == "2")
			{
				if (SelectedId != "")
				{
					var selArr = SelectedId.Split(',');
					foreach (var sel in selArr)
					{
						var empl = new Employee(sel);
						if (!empl.Id.IsNullEmptyOrZero())
						{
							if (EmplListChoice != null && !EmplListChoice.ContainsKey(Convert.ToInt32(empl.Id)))
								EmplListChoice.Add(Convert.ToInt32(empl.Id), empl.FullName);
						}
					}
				}
				JS.Write("$('#divSelected').css('display','block'); users_search.setDataSize();");
				RenderSelectedEmployee();
			}
			else
			{
				JS.Write("users_search.setDataSize();");
			}

			if (!V4IsPostBack && !string.IsNullOrEmpty(SearchText))
			{
				SetSearchValue(SearchText);
				LoadDataUser(SearchText);
			}

		}

		private void SetSearchValue(string value)
		{
			JS.Write($"$('#tbSearch').val('{ HttpUtility.JavaScriptStringEncode(value)}');");
		}


		/// <summary>
		///     Загрузка данных в соответствии с выбранным значением в дереве
		/// </summary>
		/// <param name="id">Идентификатор выбранного значения в дереве</param>
		private void LoadTreeViewData(string id)
		{
			LoadDataUser(int.Parse(id));
			RestoreCursor();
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
				case "LoadTreeViewData":
					LoadDataUser(int.Parse(param["Id"]));
					RestoreCursor();
					break;
				case "Search":
					LoadDataUser(param["Value"]);
					RestoreCursor();
					break;
				case "EmplChoice":
					{
						var emplId = int.Parse(param["Id"]);
						var emplName = param["Name"];
						if (!EmplListChoice.ContainsKey(emplId))
						{
							EmplListChoice.Add(emplId, emplName);
						}

						RenderSelectedEmployee();

						break;
					}
				case "EmplChoiceDelete":
					{
						var emplId = int.Parse(param["Id"]);
						if (EmplListChoice.ContainsKey(emplId))
						{
							EmplListChoice.Remove(emplId);
						}
						RenderSelectedEmployee();
						break;
					}
				default:
					base.ProcessCommand(cmd, param);
					break;
			}
		}

		/// <summary>
		///     Инициализация/создание кнопок меню
		/// </summary>
		private void SetMenuButtons()
		{
			var btnEdit = MenuButtons.Find(btn => btn.ID == "btnEdit");
			RemoveMenuButton(btnEdit);

			var btnSave = MenuButtons.Find(btn => btn.ID == "btnSave");
			RemoveMenuButton(btnSave);

			var btnApply = MenuButtons.Find(btn => btn.ID == "btnApply");
			RemoveMenuButton(btnApply);

			var btnReCheck = MenuButtons.Find(btn => btn.ID == "btnReCheck");
			RemoveMenuButton(btnReCheck);
		}

		/// <summary>
		///     Загрузка данных в соответствии с выбранным значением в дереве
		/// </summary>
		/// <param name="id">Идентификатор выбранного значения в дереве</param>
		private void LoadDataUser(int id)
		{
			if (!string.IsNullOrEmpty(SearchText) && FirstLoad)
			{
				FirstLoad = false;
				return;
			}

			if (id == 0)
			{
				gridEmployees.ClearGridData();
				return;
			}

			LocationId = id;
			SetSearchValue("");
			SetEmployeeGridDataSource();
		}

		private void LoadDataUser(string searchText)
		{
			if (searchText == "")
			{
				return;
			}

			LocationId = null;
			SetEmployeeGridDataSource(searchText);
		}

		private void RefreshGridData()
		{
			gridEmployees.RefreshGridData();
		}


		/// <summary>
		///     Отрисовка таблицы сотрудников
		/// </summary>
		private void SetEmployeeGridDataSource(string searchText = "")
		{
			string _userState = null;
			if (UserState.HasValue)
			{
				for (var i = 0; i < UserState.Value; i++)
					_userState += i.ToString();
			}

			var sqlParams = new Dictionary<string, object> { { "@Search", searchText }, { "@КодПодразделения", LocationId }, { "@Состояние", _userState } };

			if (LocationId != 0 && LocationId != null)
			{
				sqlParams.Add("@ВключаяПодчиненныеПодразделения", chkIncludeSubDep.Checked ? 1 : 0);
			}

			var listColumnVisible = new List<string>
	    {
		"КодСотрудника",
		"КодОбщегоСотрудника"
	    };

			//gridEmployees.GridAutoSize = false;
			//gridEmployees.IsWitdthFull = true;
			//gridEmployees.ShowGroupPanel = false;
			//gridEmployees.ExistServiceColumn = false;
			//gridEmployees.ExistServiceColumnDetail = false;
			//gridEmployees.ShowFilterPanel = false;
			//gridEmployees.ShowFilterOptions = false;
			//gridEmployees.ShowPageBar = false;


			gridEmployees.IsMinHeight = false;
			gridEmployees.ShowGroupPanel = false;
			gridEmployees.ShowFilterOptions = false;
			gridEmployees.AlwaysShowHeader = false;
			gridEmployees.GridOverFlow = true;
			gridEmployees.IsFixedHeader = true;
			gridEmployees.IsWitdthFull = true;

			gridEmployees.ExistServiceColumn = false;
			gridEmployees.ExistServiceColumnDetail = false;

			
			gridEmployees.ShowPageBar = false;
			




			gridEmployees.EmptyDataString = Resx.GetString(searchText == "" ? "Inv_msgNoEmployeesAtLocation" : "Users_msgSearchNotFound");
			gridEmployees.SetDataSource(Kesco.Lib.Entities.SQLQueries.SP_Сотрудники_Поиск, Config.DS_user, CommandType.StoredProcedure, sqlParams);

			//gridEmployees.Settings.ColumnDisplayVisibleIfHasValue = new Dictionary<string, bool> { { "Группа", false } };
			gridEmployees.Settings.ColumnDisplayVisibleIfHasValue = new List<string> { "ОбщийСотрудник" };

			gridEmployees.Settings.SetColumnDisplayVisible(listColumnVisible, false);

			gridEmployees.Settings.SetColumnHeaderAlias("Сотрудник", Resx.GetString("Inv_lblEmployee"));
			gridEmployees.Settings.SetColumnNoWrapText("Сотрудник");


			gridEmployees.Settings.SetColumnHeaderAlias("ОбщийСотрудник", Resx.GetString("Users_lblGeneralEmployee"));
			gridEmployees.Settings.SetColumnNoWrapText("ОбщийСотрудник");


			if (!ReturnId.IsNullEmptyOrZero())
			{
				gridEmployees.ExistServiceColumnReturn = true;

				gridEmployees.SetServiceColumnReturn(ReturnId == "2" ? "users_search.choice" : "users_search.return", new List<string> { "КодСотрудника", "Сотрудник" }, Resx.GetString("ppBtnChoose"));
			}

			gridEmployees.Settings.SetColumnRender("Сотрудник", RenderColumnEmployee);
			gridEmployees.Settings.SetColumnRender("ОбщийСотрудник", RenderColumnGroup);

			gridEmployees.RefreshGridData();

			if (searchText == "")
				JS.Write("$('#divSearchResult').hide();");
			else if (gridEmployees.GеtRowCount() > 0)
				JS.Write("$('#divSearchResult').show();");
		}

		private void RenderColumnGroup(TextWriter w, DataRow dr, int? rowIndex = null, int? rowsCount = null)
		{
			w.Write("<td>");
			var htmlId = Guid.NewGuid().ToString();
			RenderLinkPerson(w, htmlId, dr["КодОбщегоСотрудника"].ToString(), dr["ОбщийСотрудник"].ToString(), CallerTypeEnum.Employee);
			w.Write("</td>");
		}

		private void RenderColumnEmployee(TextWriter w, DataRow dr, int? rowIndex = null, int? rowsCount = null)
		{
			w.Write("<td>");
			var htmlId = Guid.NewGuid().ToString();

			RenderLinkPerson(w, htmlId, dr["КодСотрудника"].ToString(), dr["Сотрудник"].ToString(), CallerTypeEnum.Employee);

			w.Write("</td>");
		}

		/// <summary>
		///     Сформировать сообщение об ошибках
		/// </summary>
		public void RenderErrors(List<string> li, string text = null)
		{
			using (var w = new StringWriter())
			{
				foreach (var l in li)
					w.Write("<div style='white-space: nowrap;'>{0}</div>", l);

				ShowMessage(w + text, Resx.GetString("errIncorrectlyFilledField"), MessageStatus.Error, "", 500, 200);
			}
		}

		protected void RenderSelectedEmployee()
		{
			using (var w = new StringWriter())
			{
				if (EmplListChoice.Count == 0)
				{
					w.Write("<div class=\"v4Grid\" style=\"overflow: hidden;text-align:center;\">");
					w.Write("<span>{0} !!!</span>", Resx.GetString("Users_lblNoChoiceEmployee"));
				}
				else
				{
					w.Write("<div class=\"v4Grid\" style=\"overflow: hidden;\">");
					w.Write("<table class=\"grid\" style=\"table-layout:fixed\">");
					w.Write($"<tr class=\"gridHeader\"><td></td><td>{Resx.GetString("Inv_lblEmployee")}</td></tr>");
					foreach (var emplItem in EmplListChoice)
					{
						w.Write(
						    $"<tr><td><span class=\"ui-icon ui-icon-delete\" style=\"cursor:pointer\" onclick=\"users_search.choiceDelete({emplItem.Key});\"></td>");
						w.Write("<td style=\"white-space: nowrap;\">");
						RenderLinkPerson(w, "lnk_" + emplItem.Key, emplItem.Key.ToString(), emplItem.Value, CallerTypeEnum.Employee);
						w.Write("</td></tr>");
					}

					w.Write("</table>");
				}

				w.Write("</div><br/>");

				JS.Write("$('#divEmplSelected').html('{0}');", HttpUtility.JavaScriptStringEncode(w.ToString()));

			}

			using (var w = new StringWriter())
			{
				var btnChoiceSave = new Button
				{
					ID = "btnChoiceSave",
					V4Page = this,
					Text = Resx.GetString("cmdSave"),
					Width = 107,
					IconJQueryUI = ButtonIconsEnum.Save,
					OnClick = $"users_search.returnArray('{SelectedEmployees}');",
					Style = "margin-right: 5px;"
				};

				btnChoiceSave.RenderControl(w);

				var btnChoiceCancel = new Button
				{
					ID = "btnChoiceCancel",
					V4Page = this,
					Text = Resx.GetString("cmdCancel"),
					Width = 107,
					IconJQueryUI = ButtonIconsEnum.Cancel,
					OnClick = "v4_closeWindow();",
					Style = "margin-right: 11px;"
				};

				btnChoiceCancel.RenderControl(w);

				JS.Write("$('#divButtons').html('{0}');", HttpUtility.JavaScriptStringEncode(w.ToString()));
			}
		}

		protected override void EntityFieldInit()
		{
			base.EntityFieldInit();

			var includeCheck = UserSubOrganisations = parametersManager.GetDbParameterValue(paramName_Sub);

			if (string.IsNullOrEmpty(includeCheck))
				includeCheck = "true";

			chkIncludeSubDep.Checked = includeCheck.Equals("true");
		}
		protected override void EntityInitialization(Entity copy = null)
		{
			parametersManager = new AppParamsManager(ClId, new StringCollection { paramName_Sub });

		}


		protected void chkIncludeSubDep_OnChanged(object sender, ProperyChangedEventArgs e)
		{
			parametersManager.SetDbParameterValue(paramName_Sub, chkIncludeSubDep.Checked ? "true" : "false", true);

			if (LocationId != null)
				LoadDataUser(Convert.ToInt32(LocationId));
		}
	}
}