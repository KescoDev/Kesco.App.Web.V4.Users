<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserFilling.aspx.cs" Inherits="Kesco.App.Web.V4.Users.UserFilling" %>

<%@ Register TagPrefix="v4dbselect" Namespace="Kesco.Lib.Web.DBSelect.V4" Assembly="DBSelect.V4" %>
<%@ Register TagPrefix="v4control" Namespace="Kesco.Lib.Web.Controls.V4" Assembly="Controls.V4" %>
<!DOCTYPE html>

<html>
<head runat="server">
	<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
	<title></title>
	<link rel="stylesheet" type="text/css" href="Kesco.UserFilling.css" />
	<script type="text/javascript" src="Kesco.UserFilling.js"></script>
</head>
<body>
	<form id="mvcDialogResult" action="<%= Request["callbackUrl"] %>" method="post">
		<input type="hidden" name="escaped" value="0" />
		<input type="hidden" name="control" value="" />
		<input type="hidden" name="callbackkey" value="" />
		<input type="hidden" name="multiReturn" value="" />
		<input type="hidden" name="value" value="" />
	</form>
	<script language="javascript" type="text/javascript">
		function returnMvcDialogResult(value, mvc4, doEscape, control, callbackkey, multiReturn) {
			var form = document.getElementById('mvcDialogResult');
			if (!form) return;

			var val = JSON.stringify(value);

			form.elements["value"].value = doEscape ? escape(val) : val;

			form.elements["control"].value = control;
			form.elements["callbackkey"].value = callbackkey;
			form.elements["multiReturn"].value = multiReturn;

			form.elements["escaped"].value = doEscape ? "1" : "0";
			form.submit(doEscape);
			if (mvc4) closeWindow();
		}

		function closeWindow() {
			var ver = parseFloat(navigator.appVersion.split('MSIE')[1]);
			if (parent.window != null) {
				if (ver < 7) {
					parent.window.opener = this;
				} else {
					parent.window.open('', '_parent', '');
				}
				parent.window.close();
			} else {
				if (ver < 7) {
					window.opener = this;
				} else {
					window.open('', '_parent', '');
				}
				window.close();
			}
		}
	</script>

	<%= RenderDocumentHeader() %>
	<div class="v4formContainer">
		<div class="floatLeft marginL marginT2" id="divSotrudnik"></div>
		<div class="clearLeft"></div>

		<table id="tblMain" class="marginT2">
			<tr>
				<td>Первый день отсутствия:
				</td>
				<td>
					<v4control:DatePicker ID="efDateFrom" runat="server" TabIndex="1"></v4control:DatePicker>
				</td>
			</tr>
			<tr>
				<td>День выхода на работу: 
				</td>
				<td>
					<v4control:DatePicker ID="efDateTo" runat="server" TabIndex="2"></v4control:DatePicker>
				</td>
			</tr>
			<tr>
				<td>Исполняющий обязанности:
				</td>
				<td class="forDbs">
					<v4dbselect:DBSEmployee ID="efVicarious" runat="server" Width="300" TabIndex="3"></v4dbselect:DBSEmployee>
				</td>
			</tr>
			<tr>
				<td>Документ - основание:
				</td>
				<td class="forDbs">
					<v4dbselect:DBSDocument ID="efDocument" runat="server" Width="300" TabIndex="4"></v4dbselect:DBSDocument>
				</td>
			</tr>
			<tr>
				<td style="vertical-align: top;">Примечание:
				</td>
				<td>
					<v4control:TextArea ID="efDescription" runat="server" TabIndex="5" Width="300"></v4control:TextArea>
				</td>
			</tr>
		</table>
	</div>
	<div class="v4pageFooter">
		<v4control:Changed ID="efChanged" runat="server" />
	</div>

</body>
</html>
