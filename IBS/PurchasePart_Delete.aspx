<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PurchasePart_Delete.aspx.vb" Inherits="IBS.PurchasePart_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Parameter - Purchase Part - Delete</h2>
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

                <td style="width: 150px"><b>PP Code</b></td>
                <td style="width: 920px">
                            <asp:Label ID="lblPurchasePartCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
            
                   <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>PP Name</b></td>
                <td style="height: 30px; width: 920px;">
                    <asp:Label ID="lblPurchasePartName" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Brand </b></td>
                <td style="width: 920px"> 
                            <asp:HiddenField ID="hfbrand" runat="server" />
                                <asp:Label ID="lblBrand" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td> </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Type</b></td>
                <td style="height: 30px; width: 920px;">
                             <asp:Label ID="lblType" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                         </td>
            </tr>
           



            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>UOM</b></td>
                <td style="width: 920px"> 
                            <asp:HiddenField ID="hfUom" runat="server" />
                         <asp:Label ID="lblUom" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td> </tr>


            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px">
                                <b>Category</b> 
                            </td>
                            <td style="width: 920px">
                              <asp:Label ID="lblCategory" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                            </td>
                            </tr>

            <tr style="vertical-align: middle;">
                            <td style="height: 30px; width: 150px;">
                                <b>Sub Category</b> 
                            </td>
                            <td style="height: 30px; width: 920px;">
                                    <asp:Label ID="lblSubCategory" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                            </td>
                            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Durability</b></td>
                <td style="height: 30px; width: 920px;">
                <asp:Label ID="lblDurability" Width="75px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                     &nbsp;<asp:Label ID="lblTypeDurability" runat="server" CssClass="LblNoWidth" Height="18px" Width="100px"></asp:Label>
                </td>              
            </tr>
            
                        <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Description</b></td>
                <td style="height: 30px; width: 920px;"><asp:TextBox ID="txtDescription" Width="400px" rows="5" runat="server" CssClass="Txt" TextMode ="MultiLine" Enabled ="false"></asp:TextBox></td>
            </tr>

  
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
