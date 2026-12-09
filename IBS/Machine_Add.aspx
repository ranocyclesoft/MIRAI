<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Machine_Add.aspx.vb" Inherits="IBS.Machine_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

    function OpenPopupAssetMachine(ctrl1, ctrl2) {
        window.open("PopUp/PopAssetMachine.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getAssetMachineValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        __doPostBack(ctrl2, '');
    }

    function OpenPopupDepartment(ctrl1, ctrl2) {
        window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function OpenPopupUOM(ctrl1, ctrl2) {
        window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getUOMValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    //function OpenPopupChamber(ctrl1, ctrl2) {
    //    window.open("PopUp/PopChamber.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
    //    return false;
    //}

    //function getChamberValue(ctrl1, ctrl2, val1, val2) {
    //    document.getElementById(ctrl1).value = val1;
    //    document.getElementById(ctrl2).value = val2;
    //}

    </script>

    <h2>Parameter - Machine - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="vertical-align:middle;">
                <td style="width: 150px"><b>Machine Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtMachineCode" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Machine Name<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> 
                            <asp:HiddenField ID="hfMachineName" runat="server" />
                            <asp:TextBox ID="txtMachineName" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseMachineName" runat="server" Text="..." CssClass="Btn" />
                     </td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px; height: 34px;"><b>Plant</b></td>
                <td style="width: 79%; height: 34px;">               
                          <asp:HiddenField ID="hfPlant" runat="server" />
                    <asp:TextBox ID="txtPlant" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>               
                    </td>      
                     
            </tr>

               <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Year Purchase</b></td>
                <td style="height: 30px"><asp:TextBox ID="txtYearPurchase" Width="75px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    </td>   
            </tr>

       <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Machine Type<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtMachineType" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

      <tr style="vertical-align:middle;">
                <td style="width: 150px; height: 30px;"><b>Machine Status</b></td>
              <td style="height: 30px">
                     <asp:DropDownList ID="ddlMachineStatus" runat="server" CssClass="comboBox"  
                                    Width="190px">
                                    <asp:ListItem Value="Ready to Use">Ready to Use</asp:ListItem>
                                    <asp:ListItem Value="Service">Service</asp:ListItem>
                                    <asp:ListItem Value="Stop">Stop</asp:ListItem>
                                </asp:DropDownList>
                </td>
            </tr>

            
   <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Location</b></td>
                <td>
                     <asp:DropDownList ID="ddlLocation" runat="server" CssClass="comboBox"  
                                    Width="190px">
                                    <asp:ListItem Value="WIP 1">WIP 1</asp:ListItem>
                                    <asp:ListItem Value="WIP 2">WIP 2</asp:ListItem>
                                    <asp:ListItem Value="WIP 3">WIP 3</asp:ListItem>
                                    <asp:ListItem Value="WIP 4">WIP 4</asp:ListItem>
                                     <asp:ListItem Value="WIP 5">WIP 5</asp:ListItem>
                                     <asp:ListItem Value="WIP 6">WIP 6</asp:ListItem>
                                      <asp:ListItem Value="WIP 7">WIP 7</asp:ListItem>
                                </asp:DropDownList>
                </td>
            </tr>

              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Department<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfDepartment" runat="server" />
                            <asp:TextBox ID="txtDepartment" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseDepartment" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                 <%--<tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Steam Chamber <font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfChamber" runat="server" />
                            <asp:TextBox ID="txtChamber" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseChamber" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Dimension<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtMachineLength" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtMachineWidth" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtMachineLength" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtMachineWidth" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>UOM Dimension<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"> <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomDimension" runat="server" />
                            <asp:TextBox ID="txtUomDimension" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomDimension" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

        

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" Rows ="5" runat="server" 
                        CssClass="Txt" TextMode="MultiLine"></asp:TextBox></td>
            </tr>

        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
