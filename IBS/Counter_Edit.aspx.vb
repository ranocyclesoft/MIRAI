Imports ClsMaxfoss
Imports System.IO
Imports System.Data

Public Class Counter_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            If String.IsNullOrEmpty(Session("CounterEdit.Pk").ToString) Then
                                Response.Redirect("Counter_View.aspx")
                            End If

                            Dim cModule As New ClsCounter
                            Dim cBranch As New clsBranch
                            Dim dsModule As New DataTable
                            Dim dsBranch As New DataTable
                            If cModule.RetrieveModule(dsModule, strErrorMessage) Then
                                cboModule.DataSource = dsModule
                                cboModule.DataMember = "DefaultView"
                                cboModule.DataValueField = "Module"
                                cboModule.DataBind()

                                If cBranch.RetrieveBranch(dsBranch, strErrorMessage) Then
                                    cboPlant.DataSource = dsBranch
                                    cboPlant.DataMember = "DefaultView"
                                    cboPlant.DataValueField = "Plant"
                                    cboPlant.DataBind()
                                End If
                            End If

                            Dim PkId As String = Session("CounterEdit.Pk")

                            Dim cCounter As New ClsCounter
                            cCounter.PkCounter = PkId
                            If cCounter.RetrieveCounters(strErrorMessage) Then
                                cboModule.SelectedValue = cCounter.ModuleCounter
                                cboPlant.SelectedValue = cCounter.FkPlant
                                txtcounter.Text = cCounter.Counter
                                txtfirst.Text = cCounter.First
                                txtmiddle.Text = cCounter.Middle
                                txtlast.Text = cCounter.Last
                                txtdigit.Text = cCounter.Digit
                                'txtExample.Text = cCounter.Example
                                Dim kode As String
                                kode = ""

                                If Len(txtcounter.Text) < txtdigit.Text Then
                                    For i = 0 To txtdigit.Text - Len(txtcounter.Text) - 1
                                        kode = kode + "0"
                                    Next
                                End If
                                txtExample.Text = txtfirst.Text + txtmiddle.Text + txtlast.Text + CStr(Year(Now)) + CStr(Month(Now)) + kode + CStr(CInt(txtcounter.Text) + 1)

                                Dim cAuditTrail As New clsAuditTrail
                                cAuditTrail.PICBy = Session("UserPK")
                                cAuditTrail.PICDate = Date.Now
                                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If

                            End If
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Counter_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(cboModule.Text) Then
                strErrorMessage += "Module Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(cboPlant.Text) Then
                strErrorMessage += "Plant Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtfirst.Text) And String.IsNullOrEmpty(txtmiddle.Text) And String.IsNullOrEmpty(txtlast.Text) Then
                strErrorMessage += "Code Must Be Fill In. <br />"
            End If

            If String.IsNullOrEmpty(txtcounter.Text) Then
                strErrorMessage += "Counter Must Be Fill In. <br/>"
            End If

            If String.IsNullOrEmpty(txtdigit.Text) Then
                strErrorMessage += "Digit Must Be Fill In. <br/>"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCounter As New ClsCounter
            cCounter.PkCounter = Session("CounterEdit.Pk")
            cCounter.ModuleCounter = cboModule.SelectedValue
            cCounter.FkPlant = cboPlant.SelectedValue
            cCounter.Last = txtlast.Text
            cCounter.First = txtfirst.Text
            cCounter.Middle = txtmiddle.Text
            cCounter.Counter = txtcounter.Text
            cCounter.Digit = txtdigit.Text
            cCounter.Example = txtExample.Text
            cCounter.PICBy = Session("UserPK")
            'If cCounter.CheckCounter(strErrorMessage) And cCounter.ResultCounter = 0 Then
            If cCounter.EditCounter(strErrorMessage) Then
                    Dim cAuditTrail As New clsAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("UserPK")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cboModule.Text & "-" & cboPlant.Text
                    If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Response.Redirect("Counter_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            'Else
            '    strErrorMessage = "Data Have Been Exist. <br/>"
            '    Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtdigit_TextChanged(sender As Object, e As EventArgs) Handles txtdigit.TextChanged
        If String.IsNullOrEmpty(txtfirst.Text) = False Or String.IsNullOrEmpty(txtmiddle.Text) Or String.IsNullOrEmpty(txtlast.Text) Then
            If String.IsNullOrEmpty(txtdigit.Text) = False And String.IsNullOrEmpty(txtcounter.Text) = False Then
                Dim kode As String
                kode = ""

                If Len(txtcounter.Text) < txtdigit.Text Then
                    For i = 0 To txtdigit.Text - Len(txtcounter.Text) - 1
                        kode = kode + "0"
                    Next
                End If
                txtExample.Text = txtfirst.Text + txtmiddle.Text + txtlast.Text + CStr(Month(Now)) + CStr(Year(Now)) + kode + CStr(CInt(txtcounter.Text) + 1)
            End If
        End If
    End Sub
End Class