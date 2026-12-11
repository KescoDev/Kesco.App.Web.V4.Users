<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddPhoto.aspx.cs" Inherits="Kesco.App.Web.V4.Users.AddPhoto" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register TagPrefix="v4control" Namespace="Kesco.Lib.Web.Controls.V4" Assembly="Controls.V4" %>

<html>
<head runat="server">	
    <title><%=lblTitle%></title>
    <link rel="stylesheet" type="text/css" href="Kesco.AddPhoto.css" />
</head>
<body>
    <div class="v4formContainer">
        <div class="marginD"><%= RenderHeader() %></div>		
			<table>
				<tr>
					<td>
						<table>
							<tr>
								<td colSpan="3"><%=Resx.GetString("Users_lblSavePhotoParams")%></td>
							</tr>
                            <tr>
                                <td width="5%"></td>
                                <td>1) <%=Resx.GetString("Users_lblPhotoDate")%>: <%=Resx.GetString("Users_lblNoMoreOneMonth")%></td>
                                <td id="trPhotoDate" class="error" runat="server"></td>
                            </tr>
                            <tr>
                                <td></td>
                                <td>2) <%=Resx.GetString("Users_lblSizeImage")%>: <%=Resx.GetString("Users_lblPhotoSizeParams")%></td>
                                <td id="trPhotoSize" class="error" runat="server"></td>
                            </tr>
							<tr>
								<td></td>
								<td> 3) <%=Resx.GetString("Users_lblChromaticity")%>: <%=Resx.GetString("Users_lblColorParams")%></td>
								<td id="trColor" class="error" runat="server"></td>
							</tr>
							<tr>
								<td></td>
								<td>4) <%=Resx.GetString("Users_lblFormat")%>: JPEG</td>
								<td id="trFormat" class="error" runat="server"></td>
							</tr>
							<tr>
								<td></td>
								<td>5) <%=Resx.GetString("Users_lblFileSizeNoMore")%> 64K</td>
								<td id="trSize" class="error" runat="server"></td>
							</tr>
						</table>
					</td>
				</tr>
				<tr style="height:1%">
					<td id="tdAdditionalInfo" class="error" colSpan="3" height="20" runat="server"></td>
				</tr>
				<tr>
                    
                    <td >
                        <table style="width:100%">
                            <tr>
                                <td style="white-space:nowrap;">Выберите файл с фотографией:</td>
                                <td style="width: 100%">
                                    <form id="fotoUpload" action="uploader.ashx" method="post" enctype="multipart/form-data">
                                        <input type="file" id="efFile" accept="image/jpeg" style="width: 100%" onchange="users_addPhoto.selImg(this);" />
                                    </form>
                                </td>
                            </tr>
                        </table>
                    </td>
				</tr>
                <tr id="trPhotoParamEdit">
                    
                    <td >
                        <table>
                            <tr>
                                <td ><%=Resx.GetString("Users_lblDatePhoto")%>:</td>
                                <td >
                                    <v4control:DatePicker runat="server" ID="efDate"></v4control:DatePicker>
                                </td>                              
                            </tr>
                        </table>                        
                    </td>
                </tr>
				<tr id="trPhotoParam" style="display: none;">
                    <td >
                        <table cellspacing="2">
                            <tr>
                                <td noWrap><%=Resx.GetString("Users_lblDatePhoto")%>:</td>
                                <td id="tdfileTime" runat="server">                                   
                                </td>
                                <td id="tdSize" runat="server"></td>
                            </tr>
                        </table>
                    </td>
				</tr>
				<tr id="photoRow" vAlign="top">
                    <td>
                        <div id="divPhoto" style="overflow: auto;">
                            <img id="photo" style="DISPLAY: none; width:200px" border="0" />
                        </div>
                    </td>
				</tr>
			</table>	
    </div>
<script type="text/javascript" src="Kesco.AddPhoto.js?v=8"></script>
</body>
</html>
