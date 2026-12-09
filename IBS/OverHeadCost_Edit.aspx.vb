Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class OverHeadCost_Edit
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
                            btnBrowseDept.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDept.ClientID & "','" & txtDepartment.ClientID & "')")
                            txtDepartment.Attributes.Add("readonly", "readonly")

                            btnCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOA('" & hfCOA.ClientID & "','" & txtCOA.ClientID & "','" & txtOHType.ClientID & "')")
                            txtCOA.Attributes.Add("readonly", "readonly")
                            'txtOHType.Attributes.Add("readonly", "readonly")


                            If String.IsNullOrEmpty(Session("OverHeadEdit.Code")) Then
                                Response.Redirect("OverHeadCost_View.aspx")
                            End If

                            Dim PkId As String = Session("OverHeadEdit.Code")

                            Dim cOverHead As New clsFinCon
                            cOverHead.PkOverHeadCost = PkId
                            If cOverHead.RetrieveOverHeadbypk(strErrorMessage) Then
                                txtOHCode.Text = cOverHead.OHCode
                                txtOHDate.Text = cOverHead.OHDate.ToString("dd-MMM-yyyy")
                                hfDept.Value = cOverHead.FkDeptOH
                                txtDepartment.Text = cOverHead.DeptOH
                                hfCOA.Value = cOverHead.FkCOAOH
                                txtCOA.Text = cOverHead.COACodeOH
                                txtAmount.Text = FormatNumber(cOverHead.OHAmount, 2)
                                txtDescription.Text = cOverHead.DescHeaderOH.Replace("[newline]", Environment.NewLine)
                                txtOHType.Text = cOverHead.OHType


                            Else
                                Throw New Exception(strErrorMessage)
                            End If



                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByOH = Session("UserPK")
                            cAuditTrail.PICDateOH = Date.Now
                            cAuditTrail.PageOH = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionOH = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailOverHead(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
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
        Response.Redirect("OverHeadCost_View.aspx")
    End Sub

    Protected Sub txtAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAmount.TextChanged
        txtAmount.Text = FormatNumber(txtAmount.Text, 2)
    End Sub


    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtDepartment.Text) Then
                strErrorMessage += "Department Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtOHType.Text) Then
                strErrorMessage += "Over Head Type Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtCOA.Text) Then
                strErrorMessage += "COA Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If hfDept.Value = "" Then
                hfDept.Value = 0
            End If
            If hfCOA.Value = "" Then
                hfCOA.Value = 0
            End If





            Dim cOverHead As New clsFinCon
            cOverHead.PkOverHeadCost = Session("OverHeadEdit.Code")

            cOverHead.FkDeptOH = hfDept.Value
            cOverHead.OHType = txtOHType.Text
            cOverHead.OHAmount = txtAmount.Text
            cOverHead.DescHeaderOH = txtDescription.Text
            cOverHead.FkCOAOH = hfCOA.Value

            'cBankRecon.PICPositionoh = Session("PkPosition")
            cOverHead.PICByBR = Session("UserPK")
            cOverHead.PICDateBR = Date.Now





            If cOverHead.EditOverHead(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeOH = "Edit"
                cAuditTrail.PICByOH = Session("UserPK")
                cAuditTrail.PICDateOH = Date.Now
                cAuditTrail.PageOH = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionOH = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtOHCode.Text
                If Not cAuditTrail.CreateActionTrailOverHead(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("OverHeadCost_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class