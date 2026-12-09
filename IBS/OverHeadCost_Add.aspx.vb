Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Public Class OverHeadCost_Add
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

                            btnBrowseDept.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDept.ClientID & "','" & txtDepartment.ClientID & "')")
                            txtDepartment.Attributes.Add("readonly", "readonly")

                            btnCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOA('" & hfCOA.ClientID & "','" & txtCOA.ClientID & "','" & txtOHType.ClientID & "')")
                            txtCOA.Attributes.Add("readonly", "readonly")
                            txtOHType.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByOH = Session("UserPK")
                            cAuditTrail.PICDateOH = Date.Now
                            cAuditTrail.PageOH = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionOH = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailOverHead(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If



                            txtAmount.Text = 0
                            txtOHDate.Text = Date.Now.ToString("dd-MMM-yyyy")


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
        Response.Redirect("OverHeadCost_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtDepartment.Text) Then
                strErrorMessage += "Department Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtOHType.Text) Then
                strErrorMessage += "Over Head Type Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtCOA.Text) Then
                strErrorMessage += "COA Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If hfDept.Value = "" Then
                hfDept.Value = 0
            End If

            If hfCOA.Value = "" Then
                hfCOA.Value = 0
            End If



            Dim cCounter As New ClsCounter

            Dim strCode As String
            cCounter.ModuleCounter = "Overhead Cost"
            cCounter.FkPlant = 0
            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cOverHead As New clsFinCon
            cOverHead.OHCode = strCode
            cOverHead.FkDeptOH = hfDept.Value
            cOverHead.OHType = txtOHType.Text
            cOverHead.OHAmount = txtAmount.Text
            cOverHead.DescHeaderOH = txtDescription.Text
            cOverHead.FkCOAOH = hfCOA.Value

            cOverHead.PICPositionOH = Session("PkPosition")
            cOverHead.PICByOH = Session("UserPK")
            cOverHead.PICDateOH = Date.Now




            If cOverHead.CreateOverHead(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Overhead Cost' "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeOH = "Create New"
                cAuditTrail.PICByOH = Session("UserPK")
                cAuditTrail.PICDateOH = Date.Now
                cAuditTrail.PageOH = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionOH = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtOHCode.Text
                If Not cAuditTrail.CreateActionTrailOverHead(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("OverHeadCost_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtAmount_TextChanged(sender As Object, e As EventArgs) Handles txtAmount.TextChanged
        txtAmount.Text = FormatNumber(txtAmount.Text, 2)
    End Sub


End Class