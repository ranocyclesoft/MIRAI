Imports System.Web.Configuration

Public Class MasterPage
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim ExpErr As Boolean = True
        Try
            Dim Cont As Page = HttpContext.Current.CurrentHandler
            If Cont.AppRelativeVirtualPath.Contains("~/Default") Then
                If Cont.Page.IsPostBack Then
                    ExpErr = False
                Else
                    Session.Contents.RemoveAll()
                    ExpErr = False
                End If

            Else

                If Session.Contents.Count > 0 Then
                    Label1.Text = "Welcome " & Session("Username") & " - " & Session("EmpName")
                    'Label2.Text = "Branch " + Session("BranchName")
                    Label3.Text = "Last Login " + Session("LastLogin")
                    ExpErr = False
                End If

            End If
        Catch ex As Exception

        Finally
            If ExpErr Then
                Response.Redirect("Default")
            End If
        End Try

    End Sub

End Class