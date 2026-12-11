<%@ Page language="c#" Codebehind="PhotoList.aspx.cs" AutoEventWireup="True" Inherits="Kesco.App.Web.V4.Users.PhotoList" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html>
<head runat="server">
    <title><%=Resx.GetString("Users_lblPhoto")%></title>
</head>
<body>
<div id="divMain" style="overflow: auto;">
    <%RenderPhotoList(Response.Output);%>
</div>
</body>
<script type="text/javascript">
    $(document).ready(function () {
        SetDataSize();

        $(window).resize(function () {
            SetDataSize();
        });
    });

    function SetDataSize() {
        var hDivGrid = $(window).height() - 10;
        $('#divMain').css({ 'height': hDivGrid + 'px' });
    }
</script>

</html>
