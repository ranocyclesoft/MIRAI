Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class COA_Delete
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
                            If String.IsNullOrEmpty(Session("COADelete.Pk").ToString) Then
                                Response.Redirect("COA_View.aspx")
                            End If
                            Dim PkId As String = Session("COADelete.Pk")

                            BindCOA()
                            'BindCurrency()

                            Dim cCOA As New clsFinCon
                            cCOA.Pk_MsCOA = PkId
                            If cCOA.RetrieveCOAViewXLS(dsData, strErrorMessage) Then
                                txtCOACode.Text = cCOA.COACode
                                txtCOAName.Text = cCOA.COAName
                                ddllevel.SelectedValue = cCOA.COALevel
                                ddltypecoa.SelectedValue = cCOA.COAType
                                ddlmasterno.SelectedValue = cCOA.FkParent
                                'ddlCOAMasterNo.SelectedValue = cCOA.FkCoaChild
                                ddlCOAGrup.SelectedValue = cCOA.COAGrup
                                ddlCOAReport.SelectedValue = cCOA.COAReport
                                ddlpositioncoa.SelectedValue = cCOA.PositionCOA
                                txtbranch.Text = cCOA.BranchCOA
                                hfBranch.Value = cCOA.FkBranch
                                txtCurrencyCOA.Text = cCOA.CurrencyCOA
                                hfCurrency.Value = cCOA.FkCurrency

                                'If cVehicle.DescriptionVehicle.ToString <> Nothing Then
                                '    txtDescription.Text = cVehicle.DescriptionVehicle.Replace("[newline]", Environment.NewLine)
                                'End If

                                'hfPosition.Value = cDriver.FkPosition
                                'txtPosition.Text = cDriver.NamePosition
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            '    Dim dsDetil As New DataSet
                            '    If cCOA.RetrieveDetilCOA(dsDetil, strErrorMessage) Then
                            '        ViewState("COA_Detail.dtGrup") = ""
                            '        Dim dtAccount As DataTable = dsDetil.Tables(1)
                            '        gvGrup.DataSource = dtAccount
                            '        gvGrup.DataBind()
                            '        ViewState("COA_Detail.dtGrup") = dtAccount

                            '        ViewState("COA_Detail.dtGrupChild") = ""
                            '        Dim dtContact As DataTable = dsDetil.Tables(2)
                            '        GvGrupChild.DataSource = dtContact
                            '        GvGrupChild.DataBind()
                            '        ViewState("COA_Detail.dtGrupChild") = dtContact
                            '    End If
                            'Else
                            '    Throw New Exception(strErrorMessage)
                        End If

                        Dim cAuditTrail As New clsFinCon
                        cAuditTrail.PICByCOA = Session("UserPK")
                        cAuditTrail.PICDateCOA = Date.Now
                        cAuditTrail.PageCOA = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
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

        Dim SDA As SqlDataAdapter = New SqlDataAdapter("select pk_mscoa,coacode from ms_chartofaccount where COAType = 'header' and isactive = 1 ", ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        ddlmasterno.DataSource = DT
        ddlmasterno.DataTextField = "coacode"
        ddlmasterno.DataValueField = "pk_msCOA"
        ddlmasterno.DataBind()
        ddlmasterno.Items.Insert(0, New ListItem("0", "0"))


        If ddllevel.SelectedValue = 1 Then
            ddlmasterno.SelectedIndex = "0"
            ddlmasterno.Enabled = False
        End If

    End Sub
    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cVehicle As New clsFinCon
            cVehicle.Pk_MsCOA = Session("COADelete.PK")
            'cVehicle.PICByCOA = Session("UserPK")
            'cVehicle.PICDateCOA = Date.Now
            'cVehicle.COACode = txtCOACode.Text
            'cVehicle.COAName = txtCOAName.Text
            'cVehicle.COALevel = ddllevel.SelectedValue
            ''cVehicle.FkParent = ddlmasterno.SelectedValue
            'cVehicle.COAType = ddltypecoa.SelectedValue
            'cVehicle.COAReport = ddlreportcoa.SelectedValue
            'cVehicle.PositionCOA = ddlpositioncoa.SelectedValue
            'cVehicle.FkBranch = txtbranch.Text
            'cVehicle.FkCurrency = ddlcurrencycoa.SelectedValue
            'cVehicle.dtDetailCoa = ViewState("Detail")
            'If cVehicle.CheckCOA(strErrorMessage) Then
            If cVehicle.RemoveCOA(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeCOA = "Delete"
                cAuditTrail.PICByCOA = Session("UserPK")
                cAuditTrail.PICDateCOA = Date.Now
                cAuditTrail.PageCOA = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionCOA = "Deleting Page" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCOACode.Text
                If Not cAuditTrail.CreateActionTrailCOA(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("COA_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("COA_View.aspx")
    End Sub
    'Sub BindCurrency()

    '    Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

    '    Dim SDA As SqlDataAdapter = New SqlDataAdapter("select CurrencyCode from ms_currency where isActive = 1 ", ConnectionString)

    '    Dim DT As New DataTable

    '    SDA.Fill(DT)

    '    ddlcurrencycoa.DataSource = DT
    '    ddlcurrencycoa.DataTextField = "currencycode"
    '    ddlcurrencycoa.DataValueField = "currencycode"
    '    ddlcurrencycoa.DataBind()
    '    ddlcurrencycoa.Items.Insert(0, New ListItem("", "0"))


    'End Sub
End Class