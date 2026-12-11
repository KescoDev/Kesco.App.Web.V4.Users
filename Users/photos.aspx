<%@ Page language="c#" Codebehind="Photos.aspx.cs" AutoEventWireup="True" Inherits="Kesco.App.Web.V4.Users.Photos" %>
<%@ Register TagPrefix="v4control" Namespace="Kesco.Lib.Web.Controls.V4" Assembly="Controls.V4" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html>
<head runat="server">		
    <title><%=lblTitle%></title>
    <link rel="stylesheet" type="text/css" href="cropper.min.css" />
    <script type="text/javascript" src="cropper.min.js"></script>
    <script type="text/javascript" src="jquery-cropper.min.js"></script>
</head>
    <body style="" onSelectStart="return false;">
    <div class="v4formContainer">
        <div class="marginD"><%= RenderHeader() %></div>
        <div class="marginL">
	        <div id="divListOfPhotos"></div>
	        <table cellspacing="10" cellpadding="0" border="0">
		        <tr>
			        <td valign="top">
                        <img id="photo" class="cropper" style="width: 300px; display: none;"/>
                    </td>
			        
			        <td valign="top" align="center">
                        <div id="mini"><%RenderPhotoMini(Response.Output);%></div>
                        <br />				
			        </td>
		        </tr>
		        <tr id="trCrop">
			        <td align="center" style="padding:10px;">
                        <input id="btnCrop" class="ui-button ui-widget ui-state-default ui-corner-all ui-button-text-icon-primary" onclick="users_photos.displayBtns(1);" type="button" value="<%= Resx.GetString("Users_lblCreateMiniPhoto") %>" name="btnCrop" style="display:none"/>
			        </td>			
			        <td valign="top" align="center">
				        &nbsp;
			        </td>
		        </tr>
		        <tr id="trCreate" style="display:none">
			        <td align="center" style="padding:10px;" noWrap>
				        <table cellPadding="0" cellSpacing="0" width="100%" border="0">
					        <tr>
						        <td align="left">
                                    <input id="btnSave" class="ui-button ui-widget ui-state-default ui-corner-all ui-button-text-icon-primary"  onclick="users_photos.crop();" type="button" value="<%= Resx.GetString("cmdSave") %>" name="btnSave" style="width: 100px"/>
						        </td>
						        <td align="right">
                                    <input id="btnCancel"  class="ui-button ui-widget ui-state-default ui-corner-all ui-button-text-icon-primary" onclick="users_photos.displayBtns(0);" type="button" value="<%= Resx.GetString("cmdCancel") %>" name="btnCancel" style="width: 100px"/>
						        </td>
					        </tr>
				        </table>
			        </td>			
			        <td valign="top" align="center">
				        &nbsp;
			        </td>
		        </tr>		
	        </table>
	
            <div class="footer">
                <v4control:Changed ID="efChanged" runat="server"/>
            </div>
        </div>

        <script type="text/javascript" src="Kesco.Photos.js?v=1"></script>

        <div id="divPhotoAdd" style="display: none; padding: 0 0 0 0;">
            <div class="v4DivTable" id="divProgressBar" style="display: none; height: 100%; position: absolute; width: 100%;">
                <div class="v4DivTableRow">
                    <div class="v4DivTableCell">
                        <img src="/styles/ProgressBar.gif" alt="wait" /><br />
                        <%= Resx.GetString("lblWait") %>...
                    </div>
                </div>
            </div>
            <div id="divFrame">
                <iframe id="ifrPhoto" style="width: 100%;" onload="users_photos.setIframeHeight();"></iframe>
            </div>
        </div>
        <div id="divPhotoParam" style="display: none; padding: 0 0 0 0;">
            <table width="100%">
                <tr>
                    <td><%= Resx.GetString("Users_lblFormat")%></td>
                    <td>
                        <v4control:Radio runat="server" id="efFormat" Name="phFormat" IsRow="True"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <%= Resx.GetString("lblQuantity")%>
                    </td>
                    <td>
                        <v4control:Radio runat="server" id="efColoring" Name="coloring" IsRow="True"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <%= Resx.GetString("Users_lblFormat")%>
                    </td>
                    <td>
                        <v4control:Number ID="efCount" runat="server" Width="20px"/>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <v4control:Button ID="btnPreView" runat="server"/>
                    </td>
                </tr>
            </table>
        </div>
    </div>
	</body>
</html>
