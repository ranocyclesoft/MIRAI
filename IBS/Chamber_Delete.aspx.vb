Imports System.IO
Imports ClsMaxfoss
Public Class Chamber_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    'BY_DM
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("ChamberDelete.Pk").ToString) Then
                                Response.Redirect("Chamber_View.aspx")
                            End If
                            Dim PkId As String = Session("ChamberDelete.Pk")

                            Dim cChamber As New ClsPPIC
                            cChamber.PkChamber = PkId
                            If cChamber.RetrieveChambers(dsData, strErrorMessage) Then
                                lblCode.Text = cChamber.ChamberCode
                                txtName.Text = cChamber.ChamberName
                                txtChamberLength.Text = cChamber.ChamberLength
                                txtChamberWidth.Text = cChamber.ChamberWidth
                                txtChamberHeight.Text = cChamber.ChamberHeight
                                'LblUomDimension.Text = cChamber.UomDimensionChamber
                                txtDescription.Text = cChamber.DescriptionChamber

                                Dim dtMachine As New DataSet
                                If cChamber.RetrieveMachineSteamChamberDetail(dtMachine, strErrorMessage) Then
                                    ViewState("MachineChamberDetail") = ""
                                    Dim dtMachine2 As DataTable = dtMachine.Tables(0)
                                    ViewState("MachineChamberDetail") = dtMachine2
                                    If dtMachine2.Rows.Count = 0 Then
                                        dtMachine2.Rows.Add()
                                        gvMachine.DataSource = dtMachine2
                                        gvMachine.DataBind()
                                    Else
                                        gvMachine.DataSource = dtMachine2
                                        gvMachine.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If


                                Dim cAuditTrail As New ClsPPIC
                                cAuditTrail.PICByChamber = Session("UserPK")
                                cAuditTrail.PICDateChamber = Date.Now
                                cAuditTrail.PageChamber = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                                cAuditTrail.DescriptionChamber = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailChamber(strErrorMessage) Then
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cChamber As New ClsPPIC
            cChamber.PkChamber = Session("ChamberDelete.Pk")
            cChamber.PICByChamber = Session("UserPK")
            cChamber.PICDateChamber = Date.Now
            If cChamber.RemoveChamber(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeChamber = "Delete"
                cAuditTrail.PICByChamber = Session("UserPK")
                cAuditTrail.PICDateChamber = Date.Now
                cAuditTrail.PageChamber = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionChamber = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cChamber.ChamberCode
                If Not cAuditTrail.CreateActionTrailChamber(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Chamber_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
                End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Chamber_View.aspx")
    End Sub
End Class