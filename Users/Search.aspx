<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="Kesco.App.Web.V4.Users.Search" %>

<%@ Register TagPrefix="csg" Namespace="Kesco.Lib.Web.Controls.V4.Grid" Assembly="Controls.V4" %>
<%@ Register TagPrefix="cstv" Namespace="Kesco.Lib.Web.Controls.V4.TreeView" Assembly="Controls.V4" %>
<%@ Register TagPrefix="v4control" Namespace="Kesco.Lib.Web.Controls.V4" Assembly="Controls.V4" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title><%=Resx.GetString("Users_lblUserEmployees")%></title>
	<link rel="stylesheet" type="text/css" href="Kesco.Search.css" />
	<script src="Kesco.Search.js" type="text/javascript"></script>
</head>
<body>
	<form id="mvcDialogResult" method="post">
		<input type="hidden" name="escaped" value="0" />
		<input type="hidden" name="control" value="" />
		<input type="hidden" name="multiReturn" value="" />
		<input type="hidden" name="value" value="" />
	</form>

	<div class="v4pageTitle"><%=Resx.GetString("Users_lblUserEmployees")%></div>
	<div class="v4formContainer">
		<div id="divMyTreeContainer" class="ui-widget-content">
			<cstv:TreeView runat="server" ID="tvUsers" />
		</div>
		<div id="divMyData" >
			<div style="overflow: hidden; position: absolute; margin-top: -30px;">
				<div id="divSearch" style="min-width: 400px;">
					<div style="display: inline-block;">
						<table>
							<tr>
								<td><span id="btnExtSearch" class="ui-icon ui-icon-search" onclick="users_search.search();" style="display: inline-block; cursor: pointer;" border="0"></span></td>
								<td>
									<input type="text" id="tbSearch" style="width: 270px;" />
								</td>

							</tr>
						</table>
					</div>
					<div  style="display: inline-block;">
						<table>
							<tr>
								<td>
									<v4control:CheckBox runat="server" ID="chkIncludeSubDep" OnChanged="chkIncludeSubDep_OnChanged" />
								</td>
								<td>
									<%=Resx.GetString("Users_lblIncludingStaff")%>
								</td>
							</tr>
						</table>
					</div>
				</div>
				<div id="divGrid" style="overflow: auto;">
					<div id="divSearchResult" style="display: none;">
						<%=Resx.GetString("Users_msgSearchResult")%>:
					</div>
					<div id="divEmployees">
						<csg:Grid runat="server" ID="gridEmployees"/>
					</div>
				</div>
				<div id="divSelected" style="overflow: hidden; display: none;">
					<div style="overflow: hidden; margin-top: 10px;"><%=Resx.GetString("Users_EmplSelected")%>:</div>
					<div id="divEmplSelected" style="overflow: auto;"></div>
					<div id="divButtons" style="overflow: hidden; margin-top: 5px"></div>
				</div>

			</div>
		</div>

	</div>
</body>
</html>
