<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="menu.ascx.vb" Inherits="IBS.menu" %>
<div id="cssmenu">
    <ul>
        <li class="active has-sub"><a href="Home"><span>Home</span></a>
            <ul>
                <li class="active has-sub"><a href="ChangePassword"><span>Change Password</span></a></li>
                <li class="last">
                    <asp:LinkButton ID="lbLogout" runat="server">LogOut</asp:LinkButton></li>
            </ul>
        </li>        
        <%=BuildUserMenu%>
    </ul>
</div>
