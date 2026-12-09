Imports System.IO
Imports ClsMaxfoss
Public Class Item_Delete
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
                            If String.IsNullOrEmpty(Session("ItemDelete.Code").ToString) Then
                                Response.Redirect("Item_View.aspx")
                            End If
                            Dim PkId As String = Session("ItemDelete.Code")

                            Dim cItem As New ClsNPD
                            cItem.Pk_MsItemParent = PkId
                            If cItem.RetrieveItembypk(strErrorMessage) Then
                                lblType.Text = cItem.ItemType
                                lblItemParentCode.Text = cItem.ItemParentCode
                                lblItemParentName.Text = cItem.ItemParentName
                                hfUOMItemParent.Value = cItem.Fk_UomItemParent
                                lblUOMItemParent.Text = cItem.UomItemParent
                                hfItemType.Value = cItem.Fk_MsItemCategory
                                lblItemType.Text = cItem.ItemCategoryName
                                lblPartNumber.Text = cItem.PartNumber
                                hfPackaging.Value = cItem.Fk_MsPackagingItem
                                lblWeight.Text = cItem.Weight
                                LblUomWeight.Text = cItem.UomWeight
                                txtSizeLength.Text = cItem.SizeLength
                                txtSizeWidth.Text = cItem.SizeWidth
                                txtSizeHeight.Text = cItem.SizeHeight
                                LblUomSize.Text = cItem.UomSize
                                lblDensity.Text = cItem.Density
                                LblUomDensity.Text = cItem.UomDensity
                                hfColor.Value = cItem.Fk_MsColorItem
                                lblColor.Text = cItem.ColorItem
                                lblVolume.Text = cItem.Volume
                                LblUomVolume.Text = cItem.UomVolume
                                lblPackaging.Text = cItem.PackagingNameItem
                                lblStatusProject.Text = cItem.StatusProject
                                lblFGChildPart.Text = cItem.FGChildPart

                                Dim dsItemChild As New DataSet
                                If cItem.RetrieveItemDetail(dsItemChild, strErrorMessage) Then
                                    ViewState("ItemChild") = ""
                                    Dim dtItemChild As DataTable = dsItemChild.Tables(0)
                                    ViewState("ItemChild") = dtItemChild
                                    If dtItemChild.Rows.Count = 0 Then
                                        dtItemChild.Rows.Add()
                                        gvItem.DataSource = dtItemChild
                                        gvItem.DataBind()
                                    Else
                                        gvItem.DataSource = dtItemChild
                                        gvItem.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsMaterial As New DataSet
                                If cItem.RetrieveItemParentMaterial(dsMaterial, strErrorMessage) Then
                                    ViewState("ItemMaterial") = ""
                                    Dim dtMaterial As DataTable = dsMaterial.Tables(0)
                                    ViewState("ItemMaterial") = dtMaterial
                                    If dtMaterial.Rows.Count = 0 Then
                                        dtMaterial.Rows.Add()
                                        gvMaterial.DataSource = dtMaterial
                                        gvMaterial.DataBind()
                                    Else
                                        gvMaterial.DataSource = dtMaterial
                                        gvMaterial.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsPurchasePart As New DataSet
                                If cItem.RetrieveItemParentPurchasePart(dsPurchasePart, strErrorMessage) Then
                                    ViewState("ItemPurchasePart") = ""
                                    Dim dtPurchasePart As DataTable = dsPurchasePart.Tables(0)
                                    ViewState("ItemPurchasePart") = dtPurchasePart
                                    If dtPurchasePart.Rows.Count = 0 Then
                                        dtPurchasePart.Rows.Add()
                                        gvPurchasePart.DataSource = dtPurchasePart
                                        gvPurchasePart.DataBind()
                                    Else
                                        gvPurchasePart.DataSource = dtPurchasePart
                                        gvPurchasePart.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsProcessCost As New DataSet
                                If cItem.RetrieveItemParentProcessCost(dsProcessCost, strErrorMessage) Then
                                    ViewState("ItemProcessCost") = ""
                                    Dim dtProcessCost As DataTable = dsProcessCost.Tables(0)
                                    ViewState("ItemProcessCost") = dtProcessCost
                                    If dtProcessCost.Rows.Count = 0 Then
                                        dtProcessCost.Rows.Add()
                                        gvProcessCost.DataSource = dtProcessCost
                                        gvProcessCost.DataBind()
                                    Else
                                        gvProcessCost.DataSource = dtProcessCost
                                        gvProcessCost.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                If lblType.Text = "Child" Then
                                    PartNumber.Visible = False
                                    Size.Visible = False
                                    Color.Visible = False
                                    Packaging.Visible = False
                                    FGChildPart.Visible = False
                                ElseIf lblType.Text = "Parent" Then
                                    PartNumber.Visible = True
                                    Size.Visible = True
                                    Color.Visible = True
                                    Packaging.Visible = True
                                    FGChildPart.Visible = True
                                End If

                                If lblFGChildPart.Text = "Child Part" Then
                                    pnlDetail.Visible = True
                                ElseIf lblFGChildPart.Text = "No Child Part" Then
                                    pnlDetail.Visible = False
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByItem = Session("UserPK")
                            cAuditTrail.PICDateItem = Date.Now
                            cAuditTrail.PageItem = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionItem = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailItem(strErrorMessage) Then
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cItem As New ClsNPD
            cItem.Pk_MsItemParent = Session("ItemDelete.Code")
            cItem.PICByItem = Session("UserPK")
            cItem.PICDateItem = Date.Now
            If cItem.RemoveItem(strErrorMessage) Then
                Dim cAuditTrail As New ClsNPD
                cAuditTrail.TypeItem = "Delete"
                cAuditTrail.PICByItem = Session("UserPK")
                cAuditTrail.PICDateItem = Date.Now
                cAuditTrail.PageItem = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionItem = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cItem.ItemParentCode
                If Not cAuditTrail.CreateActionTrailItem(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Item_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Item_View.aspx")
    End Sub
End Class