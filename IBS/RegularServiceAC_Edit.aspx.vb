Imports System.IO
Imports ClsMaxfoss

Public Class RegularServiceAC_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            btnBrowseDepart.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepart.ClientID & "','" & txtdepartemen.ClientID & "')")
                            txtdepartemen.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("RegularServiceACEdit.Pk").ToString) Then
                                Response.Redirect("RegularServiceAC_View.aspx")
                            End If
                            Dim PkId As String = Session("RegularServiceACEdit.Pk")

                            Dim cBranch As New ClsServiceAC
                            cBranch.Pk_MsAC = PkId
                            If cBranch.RetrieveACs(dsData, strErrorMessage) Then
                                txtcode.Text = cBranch.Code
                                txtroomname.Text = cBranch.Ruangan
                                txtTgl.Text = cBranch.Tanggal
                                hfDepart.Value = cBranch.FkDepartement
                                txtdepartemen.Text = cBranch.Departement
                                txtjmlac.Text = cBranch.Jumlah
                                chkindoor.Checked = cBranch.Indoor
                                chkOutdoor.Checked = cBranch.Outdoor
                                If cBranch.DescriptionAC.ToString <> Nothing Then
                                    txtDescription.Text = cBranch.DescriptionAC.Replace("[newline]", Environment.NewLine)
                                End If
                                Dim cAuditTrail As New ClsServiceAC
                                cAuditTrail.PICByAC = Session("UserPK")
                                cAuditTrail.PICDateAC = Date.Now
                                cAuditTrail.PageAC = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.DescriptionAC = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailAC(strErrorMessage) Then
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
        Response.Redirect("RegularServiceAC_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtroomname.Text) Then
                strErrorMessage += "User Group Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtjmlac.Text) Then
                strErrorMessage += "Jumlah AC Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(chkindoor.Checked) Then
                strErrorMessage += "Indoor or Outdoor Must Be Checked In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cUserGroup As New ClsServiceAC
            cUserGroup.Pk_MsAC = Session("RegularServiceACEdit.Pk")
            cUserGroup.Code = txtcode.Text
            cUserGroup.Ruangan = txtroomname.Text
            cUserGroup.Tanggal = CDate(txtTgl.Text)
            cUserGroup.FkDepartement = hfDepart.Value
            cUserGroup.Jumlah = txtjmlac.Text
            cUserGroup.Indoor = chkindoor.Checked
            cUserGroup.Outdoor = chkOutdoor.Checked
            cUserGroup.DescriptionAC = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cUserGroup.PICByAC = Session("UserPK")
            cUserGroup.PICDateAC = Date.Now
            'cUserGroup.PICBranch = Session("BranchId")
            'cUserGroup.PICPosition = Session("PositionId")
            'If cUserGroup.CheckAC(strErrorMessage) Then
            '    If cUserGroup.ResultAC = 0 Then
            If cUserGroup.EditAC(strErrorMessage) Then
                Dim cAuditTrail As New ClsServiceAC
                cAuditTrail.TypeAC = "Edit"
                cAuditTrail.PICByAC = Session("UserPK")
                cAuditTrail.PICDateAC = Date.Now
                cAuditTrail.PageAC = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionAC = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtroomname.Text
                If Not cAuditTrail.CreateActionTrailAC(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("RegularServiceAC_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'Else
            '    Throw New Exception("User Group Code Already Exist. Please Insert Different User Group Code.")
            '    End If
            'Else
            'Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class