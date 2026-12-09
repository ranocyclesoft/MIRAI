Imports System.IO
Imports ClsMaxfoss
Public Class Tooling_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("ToolingDelete.Pk").ToString) Then
                                Response.Redirect("Tooling_View.aspx")
                            End If
                            Dim PkId As String = Session("ToolingDelete.Pk")

                            Dim cTooling As New ClsPPIC
                            cTooling.Pk_MsToolingHeader = PkId
                            If cTooling.RetrieveToolingByPk(strErrorMessage) Then
                                lblToolingCode.Text = cTooling.ToolingCode
                                lblToolingName.Text = cTooling.ToolingName
                                lblToolingDate.Text = cTooling.ToolingDate.ToString("dd-MMM-yyyy")
                                'rdbToolingMaleFemale.SelectedValue = cTooling.ToolingMaleFemale
                                lblCavity.Text = cTooling.Cavity
                                lblToolingType.Text = cTooling.ToolingType
                                lblCategory.Text = cTooling.Category
                                'hfItemCode.Value = cTooling.Fk_MsItemTooling
                                'lblItemCode.Text = cTooling.ItemCodeTooling
                                'lblItemName.Text = cTooling.ItemNameTooling
                                'lblItemCategory.Text = cTooling.ItemCategoryTooling
                                'lblPartNumber.Text = cTooling.PartNumberTooling
                                hfCustomerCode.Value = cTooling.Fk_MsCustomerTooling
                                lblCustomerCode.Text = cTooling.CustomerCodeTooling
                                lblCustomerName.Text = cTooling.CustomerNameTooling
                                'hfMachine.Value = cTooling.Fk_MsMachineTooling
                                'lblMachine.Text = cTooling.MachineTooling
                                lblStartDate.Text = cTooling.ToolingStartDate.ToString("dd-MMM-yyyy")
                                lblFinishDate.Text = cTooling.ToolingFinishDate.ToString("dd-MMM-yyyy")
                                txtDimensionLength.Text = cTooling.DimensionLengthTooling
                                txtDimensionWidth.Text = cTooling.DimensionWidthTooling
                                txtDimensionHeight.Text = cTooling.DimensionHeightTooling
                                lblUomDimension.Text = cTooling.Fk_UomDimensionTooling
                                lblUomDimension.Text = cTooling.UomDimensionTooling

                                Dim dsTooling As New DataSet
                                If cTooling.RetrieveToolingDetail(dsTooling, strErrorMessage) Then
                                    ViewState("ToolingDetail") = ""
                                    Dim dtTooling As DataTable = dsTooling.Tables(0)
                                    ViewState("ToolingDetail") = dtTooling
                                    If dtTooling.Rows.Count = 0 Then
                                        dtTooling.Rows.Add()
                                        gvItem.DataSource = dtTooling
                                        gvItem.DataBind()
                                    Else
                                        gvItem.DataSource = dtTooling
                                        gvItem.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dtFGTooling As New DataSet
                                If cTooling.RetrieveToolingFGDetail(dtFGTooling, strErrorMessage) Then
                                    ViewState("ToolingFGDetail") = ""
                                    Dim dtFGTooling2 As DataTable = dtFGTooling.Tables(0)
                                    ViewState("ToolingFGDetail") = dtFGTooling2
                                    If dtFGTooling2.Rows.Count = 0 Then
                                        dtFGTooling2.Rows.Add()
                                        gvItemParent.DataSource = dtFGTooling2
                                        gvItemParent.DataBind()
                                    Else
                                        gvItemParent.DataSource = dtFGTooling2
                                        gvItemParent.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                                Dim cAuditTrail As New ClsPPIC
                                cAuditTrail.PICByTooling = Session("UserPK")
                                cAuditTrail.PICDateTooling = Date.Now
                                cAuditTrail.PageTooling = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                                cAuditTrail.DescriptionTooling = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailTooling(strErrorMessage) Then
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
            Dim cTooling As New ClsPPIC
            cTooling.Pk_MsToolingHeader = Session("ToolingDelete.Pk")
            cTooling.PICByTooling = Session("UserPK")
            cTooling.PICDateTooling = Date.Now

            If cTooling.RemoveTooling(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeTooling = "Delete"
                cAuditTrail.PICByTooling = Session("UserPK")
                cAuditTrail.PICDateTooling = Date.Now
                cAuditTrail.PageTooling = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionTooling = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cTooling.ToolingCode
                If Not cAuditTrail.CreateActionTrailTooling(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Tooling_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
                End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Tooling_View.aspx")
    End Sub
End Class