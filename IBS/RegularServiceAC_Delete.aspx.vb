Imports System.IO
Imports ClsMaxfoss

Public Class RegularServiceAC_Delete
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
                            If String.IsNullOrEmpty(Session("RegularServiceACDelete.Pk").ToString) Then
                                Response.Redirect("RegularServiceAC_View.aspx")
                            End If
                            Dim PkId As String = Session("RegularServiceACDelete.Pk")

                            Dim cBranch As New ClsServiceAC
                            cBranch.Pk_MsAC = PkId
                            If cBranch.RetrieveACs(dsData, strErrorMessage) Then
                                txtcode.Text = cBranch.Code
                                txtroomname.Text = cBranch.Ruangan
                                txtTgl.Text = cBranch.Tanggal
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

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cVehicle As New ClsServiceAC
            cVehicle.Pk_MsAC = Session("RegularServiceACDelete.Pk")
            cVehicle.PICByAC = Session("UserPK")
            cVehicle.PICDateAC = Date.Now
            cVehicle.Code = txtcode.Text
            cVehicle.Ruangan = txtroomname.Text
            cVehicle.DescriptionAC = txtDescription.Text
            If cVehicle.CheckAC(strErrorMessage) Then
                If cVehicle.RemoveAC(strErrorMessage) Then
                    Dim cAuditTrail As New ClsServiceAC
                    cAuditTrail.TypeAC = "Delete"
                    cAuditTrail.PICByAC = Session("UserPK")
                    cAuditTrail.PICDateAC = Date.Now
                    cAuditTrail.PageAC = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionAC = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtcode.Text
                    If Not cAuditTrail.CreateActionTrailAC(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("RegularServiceAC_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class