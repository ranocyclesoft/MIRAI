Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class MutationIn_Receive
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("MutationInReceive.Code")) Then
                                Response.Redirect("MutationIn_View.aspx")
                            End If
                            Dim PkId As String = Session("MutationInReceive.Code")

                            txtReceiveDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            Dim cMutationInOut As New ClsMutationInOut
                            cMutationInOut.Pk_TrMutationInOutHeader = PkId
                            If cMutationInOut.RetrieveMutationInOutByPk(dsData, strErrorMessage) Then
                                lblMutationInOutCode.Text = cMutationInOut.MutationInOutCode
                                lblDate.Text = cMutationInOut.MutationInOutDate.ToString("dd-MMM-yyyy")
                                hfPlantName.Value = cMutationInOut.Fk_MsPlant
                                txtPlantName.Text = cMutationInOut.PlantName
                                hfSourceWarehouse.Value = cMutationInOut.Fk_MsSourceWarehouse
                                txtSourceWarehouse.Text = cMutationInOut.SourceWarehouse
                                hfDestinationWarehouse.Value = cMutationInOut.Fk_MsDestinationWarehouse
                                txtDestinationWarehouse.Text = cMutationInOut.DestinationWarehouse
                                txtDescription.Text = cMutationInOut.MutationInOutDescription

                                lblCreatedBy.Text = cMutationInOut.PICCreateBy
                                lblLastApprovalStatus.Text = cMutationInOut.ApprovalStatus_MutationInOut
                                lblLastApprovedBy.Text = cMutationInOut.PICNameApprove
                                lblLastApprovalDate.Text = cMutationInOut.PICDateApprove
                                lblApprovalRemarks.Text = cMutationInOut.ApprovalRemarks_MutationInOut
                                If lblLastApprovalStatus.Text = "Full Approved" Then
                                    lblFinishWorflow.Text = "Yes"
                                Else lblFinishWorflow.Text = "No"
                                End If

                                lblStatus.Text = cMutationInOut.Status_MutationInOut
                                lblSendDate.Text = cMutationInOut.SendDate_MutationInOut.ToString("dd-MMM-yyyy")
                                lblSendRemarks.Text = cMutationInOut.SendRemarks_MutationInOut

                                Dim dsMutationInOut As New DataSet
                                If cMutationInOut.RetrieveMutationInOutDetail(dsMutationInOut, strErrorMessage) Then
                                    ViewState("MutationInOutDetail") = ""
                                    Dim dtMutationInOut As DataTable = dsMutationInOut.Tables(0)
                                    ViewState("MutationInOutDetail") = dtMutationInOut
                                    If dtMutationInOut.Rows.Count = 0 Then
                                        dtMutationInOut.Rows.Add()
                                        gvItem.DataSource = dtMutationInOut
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dtMutationInOut
                                        gvItem.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsMutationInOut
                            cAuditTrail.PICByMutationInOut = Session("UserPK")
                            cAuditTrail.PICDateMutationInOut = Date.Now
                            cAuditTrail.PageMutationInOut = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.DescriptionMutationInOut = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailMutationInOut(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("MutationIn_View.aspx")
    End Sub
    Protected Sub btnReceive_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReceive.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtReceiveRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cMutationInOut As New ClsMutationInOut
            cMutationInOut.Pk_TrMutationInOutHeader = Session("MutationInReceive.Code")
            cMutationInOut.ReceiveDate_MutationInOut = txtReceiveDate.Text
            cMutationInOut.ReceiveRemarks_MutationInOut = txtReceiveRemarks.Text
            If cMutationInOut.ReceiveMutationInOut(strErrorMessage) Then
                Dim cAuditTrail As New ClsMutationInOut
                cAuditTrail.TypeMutationInOut = "Receive"
                cAuditTrail.PICByMutationInOut = Session("UserPK")
                cAuditTrail.PICDateMutationInOut = Date.Now
                cAuditTrail.PageMutationInOut = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionMutationInOut = "Receive " & cMutationInOut.MutationInOutCode
                If Not cAuditTrail.CreateActionTrailMutationInOut(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Mutationin_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class