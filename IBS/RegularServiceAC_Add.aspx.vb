Imports System.IO
Imports ClsMaxfoss

Public Class RegularServiceAC_Add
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

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtroomname.Text) Then
                strErrorMessage += "Room Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtjmlac.Text) Then
                strErrorMessage += "Jumlah AC Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(chkindoor.Checked) Then
                strErrorMessage += "Indoor Or Outdoor Must Be Checked In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            

            Dim cUserGroup As New ClsServiceAC
            cUserGroup.Code = txtcode.text
            cUserGroup.Ruangan = txtroomname.Text
            cUserGroup.Tanggal = CDate(txtTgl.Text)
            cUserGroup.FkDepartement = hfDepart.Value
            cUserGroup.Jumlah = txtjmlac.Text
            cUserGroup.Indoor = chkindoor.Checked
            cUserGroup.Outdoor = chkOutdoor.Checked
            cUserGroup.DescriptionAC = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cUserGroup.PICByAC = Session("UserPK")
            cUserGroup.PICDateAC = Date.Now
            If cUserGroup.CheckAC(strErrorMessage) Then
                If cUserGroup.ResultAC = 0 Then
                    If cUserGroup.CreateAC(strErrorMessage) Then
                        Dim cAuditTrail As New ClsServiceAC
                        cAuditTrail.TypeAC = "Create New"
                        cAuditTrail.PICByAC = Session("UserPK")
                        cAuditTrail.PICDateAC = Date.Now
                        cAuditTrail.PageAC = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionAC = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtcode.Text
                        If Not cAuditTrail.CreateActionTrailAC(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("RegularServiceAC_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("User Group Code Already Exist. Please Insert Different User Group Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class