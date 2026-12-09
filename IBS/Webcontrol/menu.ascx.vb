Imports System.Data.SqlClient
Imports System.Configuration
Public Class menu
    Inherits System.Web.UI.UserControl
    Dim strErrorMessage As String

    Private Sub Logout()
        Dim cUser As New ClsMaxfoss.ClsSecurity
        cUser.Pk = Session("UserPk")
        If cUser.EditUserLogout(strErrorMessage) Then
            Session("GroupId") = ""
            Session("UserPk") = ""
            Session("Username") = ""
            Session("isSysAdmin") = ""

            Response.Redirect("Default")
        End If

    End Sub

    Private Function GetUserMenu() As String


        Dim SqlConn As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString())
        SqlConn.Open()

        Dim strMenu As String = ""
        Dim sqlAdapter As New SqlDataAdapter("SELECT Code_menu,Title_Menu,Link_menu FROM Sys_GroupAccess LEFT JOIN Sys_UserGroup ON Fk_UserGroup = Pk_UserGroup INNER JOIN Sys_Menu ON Fk_Menu = Pk_Menu WHERE Fk_UserGroup ='" & Session("GroupID") & "' and Level_Menu = 1 and isView_GroupAccess = 1 and HasActive_Menu = 1 order by pk_menu", SqlConn)
        Dim dt As New DataSet
        sqlAdapter.Fill(dt)
        For i = 0 To dt.Tables(0).Rows().Count - 1
            strMenu += "<li class='active has-sub'><a href='#'>" & dt.Tables(0).Rows(i).Item("Title_Menu") & "</a>"
            Dim dt2 As New DataSet
            sqlAdapter = New SqlDataAdapter("SELECT Code_menu,Title_Menu,REPLACE(Sys_Menu.Link_menu,'.aspx','') AS Link_menu FROM Sys_GroupAccess LEFT JOIN Sys_UserGroup ON Fk_UserGroup = Pk_UserGroup INNER JOIN Sys_Menu ON Fk_Menu = Pk_Menu WHERE Fk_UserGroup ='" & Session("GroupID") & "' and Level_Menu = 2 and isView_GroupAccess = 1 and HasActive_Menu = 1 and parentCode_menu = '" & dt.Tables(0).Rows(i).Item("Code_menu") & "'order by code_menu", SqlConn)
            sqlAdapter.Fill(dt2)
            If dt2.Tables(0).Rows.Count > 0 Then
                strMenu += "<ul>"
                For z = 0 To dt2.Tables(0).Rows.Count - 1
                    Dim dt3 As New DataSet
                    sqlAdapter = New SqlDataAdapter("SELECT Code_menu,Title_Menu, REPLACE(Sys_Menu.Link_menu,'.aspx','') AS Link_menu FROM Sys_GroupAccess LEFT JOIN Sys_UserGroup ON Fk_UserGroup = Pk_UserGroup INNER JOIN Sys_Menu ON Fk_Menu = Pk_Menu WHERE Fk_UserGroup ='" & Session("GroupID") & "' and Level_Menu = 3 and isView_GroupAccess = 1 and HasActive_Menu = 1 and parentCode_menu = '" & dt2.Tables(0).Rows(z).Item("Code_menu") & "'order by code_menu", SqlConn)
                    sqlAdapter.Fill(dt3)
                    If dt3.Tables(0).Rows.Count > 0 Then
                        strMenu += "<li class='has-sub'><a href='" & dt2.Tables(0).Rows(z).Item("link_menu") & "'><span>" & dt2.Tables(0).Rows(z).Item("Title_Menu") & "</span></a>"
                        strMenu += "<ul>"
                        For y = 0 To dt3.Tables(0).Rows.Count - 1
                            If y = dt3.Tables(0).Rows.Count - 1 Then
                                strMenu += "<li class='last'><a href='" & dt3.Tables(0).Rows(y).Item("link_menu") & "'><span>" & dt3.Tables(0).Rows(y).Item("Title_Menu") & "</span></a></li></ul></li>"

                            Else
                                strMenu += "<li><a href='" & dt3.Tables(0).Rows(y).Item("link_menu") & "'><span>" & dt3.Tables(0).Rows(y).Item("Title_Menu") & "</span></a></li>"
                            End If
                        Next

                    Else
                        strMenu += "<li class='has-sub'><a href='" & dt2.Tables(0).Rows(z).Item("link_menu") & "'><span>" & dt2.Tables(0).Rows(z).Item("Title_Menu") & "</span></a></li>"
                    End If
                Next
                strMenu += "</ul>"
            End If
            strMenu += "</li>"
        Next
        Return strMenu
    End Function

    Public ReadOnly Property BuildUserMenu() As String
        Get
            Return Me.GetUserMenu()
        End Get
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub lbLogout_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbLogout.Click
        If Not String.IsNullOrEmpty(Session("UserPk")) Then
            Logout()
        Else
            Response.Redirect("Default")
        End If
    End Sub
End Class