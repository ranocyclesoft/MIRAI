Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class Plant_Detail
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
                            If String.IsNullOrEmpty(Session("PlantDetail.Pk").ToString) Then
                                Response.Redirect("Plant_View.aspx")
                            End If

                            Dim PkId As String = Session("PlantDetail.Pk")

                            Dim cBranch As New clsBranch
                            cBranch.PkBranch = PkId
                            If cBranch.RetrieveBranchViewXLS(dsData, strErrorMessage) Then
                                txtBranchCode.Text = cBranch.BranchCode
                                txtBranchName.Text = cBranch.BranchName
                                txtbranchaddress.Text = cBranch.Address
                                txtvillage.Text = cBranch.Village
                                txtsubdistrict.Text = cBranch.SubDistrik
                                txtcity.Text = cBranch.City
                                txtzipcode.Text = cBranch.ZipCode
                                txtphone.Text = cBranch.Phone
                                txtfax.Text = cBranch.Fax
                                If cBranch.Description.ToString <> Nothing Then
                                    txtDescription.Text = cBranch.Description.Replace("[newline]", Environment.NewLine)
                                End If

                                If cBranch.HeadOffice Then
                                    rdbHeadOffice.SelectedValue = "1"
                                Else
                                    rdbHeadOffice.SelectedValue = "0"
                                End If

                                Dim dsDetil As New DataSet
                                If cBranch.RetrieveDetilBranch(dsDetil, strErrorMessage) Then
                                    ViewState("Branch_Detail.dtAccount") = ""
                                    Dim dtAccount As DataTable = dsDetil.Tables(0)
                                    gvAccNo.DataSource = dtAccount
                                    gvAccNo.DataBind()
                                    ViewState("Branch_Detail.dtAccount") = dtAccount

                                    ViewState("Branch_Detail.dtContact") = ""
                                    Dim dtContact As DataTable = dsDetil.Tables(1)
                                    GvContact.DataSource = dtContact
                                    GvContact.DataBind()
                                    ViewState("Branch_Detail.dtContact") = dtContact
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsBranch
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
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
        Response.Redirect("Plant_View.aspx")
    End Sub
End Class