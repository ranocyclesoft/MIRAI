<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Machine_Delete.aspx.vb" Inherits="IBS.Machine_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Parameter - Machine - Delete</h2>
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
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Machine Code</b></td>
                <td><asp:Label ID="lblMachineCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>
           
          <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Machine Name</b></td>
                <td>
                    <asp:HiddenField ID="hfMachineName" runat="server" />
                    <asp:Label ID="lblMachineName" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

               <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px; height: 34px;"><b>Plant</b></td>
                <td style="width: 79%; height: 34px;">               
                          <asp:HiddenField ID="hfPlant" runat="server" />
                   <asp:Label ID="lblPlant" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>       
                    </td>                           
            </tr>

               <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Year Purchase</b></td>
                <td style="height: 30px">
        <asp:Label ID="lblYearPurchase" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>       
                    </td>   
            </tr>

           <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Machine Type</b></td>
                <td><asp:Label ID="lblMachineType" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Machine Status</b></td>
                <td><asp:Label ID="lblMachineStatus" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>
           
               <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Location</b></td>
                <td><asp:Label ID="lblLocation" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>
           

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Department</b></td>
                <td>
                       <asp:HiddenField ID="hfDepartment" runat="server" />
                          <asp:Label ID="lblDepartment" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td> </tr>

                     <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Steam Chamber</b></td>
                <td style="height: 30px"> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfChamber" runat="server" />
                           <asp:Label ID="lblChamber" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Dimension</b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtMachineLength" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtMachineWidth" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp;<asp:Label ID="lblUomDimension" runat="server"></asp:Label>
                    
                </td>             
            </tr>


            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" Rows ="5" runat="server" 
                        CssClass="Txt" TextMode="MultiLine" Enabled="false"></asp:TextBox></td>
            </tr>

            
  
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
