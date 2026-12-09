Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Public Class COA_Edit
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



                            btnBrowseBranch.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfBranch.ClientID & "','" & txtBranch.ClientID & "')")
                            txtBranch.Attributes.Add("readonly", "readonly")

                            BtnBrowseCurrency.Attributes.Add("onclick", "javascript:return OpenPopupCurrency('" & hfCurrency.ClientID & "','" & txtCurrencyCOA.ClientID & "')")
                            txtCurrencyCOA.Attributes.Add("readonly", "readonly")



                            BindCOA()
                            If String.IsNullOrEmpty(Session("COAEdit.Pk")) Then
                                Response.Redirect("COA_View.aspx")
                            End If
                            Dim PkId As String = Session("COAEdit.Pk")

                                Dim cCOA As New clsFinCon
                                cCOA.Pk_MsCOA = PkId
                            If cCOA.RetrieveCOAViewXLS(dsData, strErrorMessage) Then
                                txtCOANo.Text = cCOA.COACode
                                txtCOAName.Text = cCOA.COAName
                                ddlCOALevel.SelectedValue = cCOA.COALevel
                                ddlCOAType.SelectedValue = cCOA.COAType
                                ddlCOAMasterNo.SelectedValue = cCOA.FkParent
                                ddlCOAGrup.SelectedValue = cCOA.COAGrup
                                ddlCOAReport.SelectedValue = cCOA.COAReport
                                ddlCOAPosition.SelectedValue = cCOA.PositionCOA
                                txtBranch.Text = cCOA.BranchCOA
                                hfBranch.Value = cCOA.FkBranch
                                txtCurrencyCOA.Text = cCOA.CurrencyCOA
                                hfCurrency.Value = cCOA.FkCurrency
                            Else
                                Throw New Exception(strErrorMessage)
                            End If
                        End If

                            Dim cAuditTrail As New clsFinCon
                        cAuditTrail.PICByCOA = Session("UserPK")
                        cAuditTrail.PICDateCOA = Date.Now
                        cAuditTrail.PageCOA = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                        cAuditTrail.DescriptionCOA = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                        If Not cAuditTrail.CreateAccessTrailCOA(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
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
    Sub BindCOA()

        Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

        Dim SDA As SqlDataAdapter = New SqlDataAdapter("select pk_mscoa,coacode from ms_chartofaccount where COAType = 'Header' and isactive = 1 and fk_MsBranch = '" & hfBranch.Value & "' ", ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        ddlCOAMasterNo.DataSource = DT
        ddlCOAMasterNo.DataTextField = "coacode"
        ddlCOAMasterNo.DataValueField = "pk_msCOA"
        ddlCOAMasterNo.DataBind()

    End Sub

    Protected Sub ddlCOALevel_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlCOALevel.SelectedIndexChanged
        Try
            If ddlCOALevel.SelectedValue <> 1 Then
                ddlCOAMasterNo.Enabled = True
                If String.IsNullOrEmpty(txtBranch.Text) = False Then
                    BindCOA()
                Else
                    ddlCOALevel.SelectedValue = 1
                    ddlCOAMasterNo.Enabled = False
                    Throw New Exception("Please Choose Plant First! <br/>")
                End If
            Else
                ddlCOAMasterNo.SelectedIndex = "0"
            ddlCOAMasterNo.Enabled = False
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
        cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCOANo.Text) Then
                strErrorMessage += "COA Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCOAName.Text) Then
                strErrorMessage += "COA Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(ddlCOALevel.Visible) Then
                strErrorMessage += "COA Level Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(ddlCOAPosition.Visible) Then
                strErrorMessage += "COA Position Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(ddlCOAReport.Visible) Then
                strErrorMessage += "COA Report Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtCurrencyCOA.Text) Then
                strErrorMessage += "Currency Must Be Selected.<br />"
            End If

            If String.IsNullOrEmpty(ddlCOAGrup.SelectedItem.Value) Then
                strErrorMessage += "COA Grup Must be selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            If String.IsNullOrEmpty(txtBranch.Text) Then
                strErrorMessage += "Branch Must Be Selected.<br />"
            End If

            Dim cCOA As New clsFinCon
            cCOA.Pk_MsCOA = Session("COAEdit.Pk")
            cCOA.COACode = txtCOANo.Text
            cCOA.COAName = txtCOAName.Text
            cCOA.COALevel = ddlCOALevel.SelectedValue
            cCOA.COAType = IIf(String.IsNullOrEmpty(ddlCOAType.SelectedItem.Value), "0", ddlCOAType.SelectedItem.Value)
            cCOA.FkParent = IIf(String.IsNullOrEmpty(ddlCOAMasterNo.SelectedValue), "0", ddlCOAMasterNo.SelectedValue)
            cCOA.COAGrup = ddlCOAGrup.SelectedValue
            cCOA.COAReport = ddlCOAReport.SelectedItem.Value
            cCOA.PositionCOA = ddlCOAPosition.SelectedItem.Value
            cCOA.FkBranch = hfBranch.Value
            cCOA.FkCurrency = hfCurrency.Value
            cCOA.PICByCOA = Session("UserPK")
            cCOA.PICDateCOA = Date.Now

            If cCOA.EditCOA(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeCOA = "Edit"
                cAuditTrail.PICByCOA = Session("UserPK")
                cAuditTrail.PICDateCOA = Date.Now
                cAuditTrail.PageCOA = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionCOA = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCOANo.Text
                If Not cAuditTrail.CreateActionTrailCOA(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("COA_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub getValueGrupCOA()
        Try
            Dim dsGrupValue As New DataSet
            Dim cCOA As New clsFinCon
            cCOA.Pk_MsCOA = ddlCOAMasterNo.SelectedValue
            If cCOA.RetrieveCOAViewbyparent(dsGrupValue, strErrorMessage) Then
                ddlCOAGrup.SelectedValue = cCOA.COAGrup
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Private Sub getValueReportCOA()
        Try
            Dim dsReportValue As New DataSet
            Dim cCOA As New clsFinCon
            cCOA.Pk_MsCOA = ddlCOAMasterNo.SelectedValue

            If cCOA.RetrieveCOAViewbyparent(dsReportValue, strErrorMessage) Then
                ddlCOAReport.SelectedValue = cCOA.COAReport
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Private Sub getValuePositionCOA()
        Try
            Dim dsPositionValue As New DataSet
            Dim cCOA As New clsFinCon
            cCOA.Pk_MsCOA = ddlCOAMasterNo.SelectedValue

            If cCOA.RetrieveCOAViewbyparent(dsPositionValue, strErrorMessage) Then
                ddlCOAPosition.SelectedValue = cCOA.PositionCOA
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub ddlCOAMasterNo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCOAMasterNo.SelectedIndexChanged

        ViewState("SearchTerm") = ddlCOAMasterNo.SelectedValue
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        getValueGrupCOA()
        getValueReportCOA()
        getValuePositionCOA()
        'ddlCOAGrup.Enabled = False
        'ddlCOAReport.Enabled = False
        'ddlCOAPosition.Enabled = False
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("COA_View.aspx")
    End Sub
End Class