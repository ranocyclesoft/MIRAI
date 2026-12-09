Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class COA_Detail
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
                            If String.IsNullOrEmpty(Session("COADetail.Pk")) Then
                                Response.Redirect("COA_View.aspx")
                            End If
                            Dim PkId As String = Session("COADetail.Pk")

                            BindCOA()
                            'BindCurrency()

                            Dim cCOA As New clsFinCon
                            cCOA.Pk_MsCOA = PkId
                            If cCOA.RetrieveCOAViewXLS(dsData, strErrorMessage) Then
                                txtCoaCode.Text = cCOA.COACode
                                txtCoaName.Text = cCOA.COAName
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

                                'If cbGroupChild.Checked = False Then
                                '    Panel1.Visible = False
                                'Else
                                '    Panel1.Visible = True
                                'End If

                                'txtDescription.Text = cCurrency.DescriptionCurrency.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            'Dim dsDataDetail As New DataSet
                            'If cCOA.RetrieveDetilCOA(dsDataDetail, strErrorMessage) Then
                            '    ViewState("COA_Detail.dtGrup") = ""
                            '    Dim dtAccount As DataTable = dsDataDetail.Tables(1)
                            '    ViewState("COA_Detail.dtGrup") = dtAccount
                            '    If dtAccount.Rows.Count = 0 Then
                            '        dtAccount.Rows.Add()
                            '        gvGrup.DataSource = dtAccount
                            '        gvGrup.DataBind()
                            '    Else
                            '        gvGrup.DataSource = dtAccount
                            '        gvGrup.DataBind()
                            '    End If

                            '    ViewState("COA_Detail.dtGrupChild") = ""
                            '    Dim dtContact As DataTable = dsDataDetail.Tables(2)
                            '    ViewState("COA_Detail.dtGrupChild") = dtContact
                            '    If dtContact.Rows.Count = 0 Then
                            '        dtContact.Rows.Add()
                            '        GvGrupChild.DataSource = dtContact
                            '        GvGrupChild.DataBind()
                            '        'gvChild.Rows(0).Cells(6).Visible = False
                            '        'gvChild.Rows(0).Cells(7).Visible = False
                            '    Else
                            '        GvGrupChild.DataSource = dtContact
                            '        GvGrupChild.DataBind()
                            '    End If
                            'Else
                            '    Throw New Exception(strErrorMessage)
                            'End If
                        End If

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByCOA = Session("UserPK")
                            cAuditTrail.PICDateCOA = Date.Now
                        cAuditTrail.PageCOA = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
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

        Dim SDA As SqlDataAdapter = New SqlDataAdapter("select pk_mscoa,coacode from ms_chartofaccount where COAType = 'Header' and isactive = 1 ", ConnectionString)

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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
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