<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ProductionPlanII_View.aspx.vb" Inherits="IBS.ProductionPlanII_View" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="asp" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit, Version=3.5.40412.0, Culture=neutral, PublicKeyToken=28f01b0e84b6d53e" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript" src="../PPICFrontendAsset/JavaScript/ProductionPlan.js "></script>
    <link rel="stylesheet" type="text/css" href="https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/4.6.0/css/bootstrap.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/v/bs4-4.6.0/jq-3.6.0/jszip-2.5.0/dt-1.13.1/b-2.3.3/b-html5-2.3.3/b-print-2.3.3/date-1.2.0/fc-4.2.1/fh-3.3.1/r-2.4.0/sc-2.0.7/sb-1.4.0/sp-2.1.0/sl-1.5.0/sr-1.2.0/datatables.min.css" />

    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.36/pdfmake.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.36/vfs_fonts.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/v/bs4-4.6.0/jq-3.6.0/jszip-2.5.0/dt-1.13.1/b-2.3.3/b-html5-2.3.3/b-print-2.3.3/date-1.2.0/fc-4.2.1/fh-3.3.1/r-2.4.0/sc-2.0.7/sb-1.4.0/sp-2.1.0/sl-1.5.0/sr-1.2.0/datatables.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/4.6.0/js/bootstrap.min.js"></script>

    <link href="https://nightly.datatables.net/css/jquery.dataTables.css" rel="stylesheet" type="text/css" />
    <script src="https://nightly.datatables.net/js/jquery.dataTables.js"></script>


    <!--Modal-->
    <div class="modal fade" id="ErrorModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                   
                    <h4 class="modal-title" id="Title"></h4>

                </div>
                <div class="modal-body" style="font-weight: bold" id="Messages">
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-primary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
    <form id="ProductionPlanII">

        <h2>Production Plan</h2>
        <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" ForeColor="red" />
        <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" ForeColor="red" />
        <br />
        <fieldset>
            <legend>Search Criteria</legend>
            <div id="SearchBox" class="form-group">
                <div class="row">
                    <div class="col-sm-3 form-group">
                        <label for="StartDate">Start Date</label>
                        <div class='input-group date' id='StartDatePicker'>
                            <input class="form-control" type="date" id ="I_StartDatePicker" />
                            <span class="input-group-addon">
                                <span class="glyphicon glyphicon-calendar"></span>
                            </span>
                        </div>
                    </div>
                    <div class="col-sm-3 form-group">
                        <label for="EndDate">End Date</label>
                        <div class='input-group date' id='EndDatePicker'>
                            <%--<input type='text' class="form-control" />--%>
                            <input class="form-control" type="date" id="I_EndDatePicker"/>
                            <span class="input-group-addon">
                                <span class="glyphicon glyphicon-calendar"></span>
                            </span>
                        </div>
                    </div>
                    <div class="col-sm-3 form-group">

                        <label for="LSOCode">Sales Order</label>
                        <input class="form-control" id="SOCode" aria-describedby="Find SalesOrder" placeholder="Search By SalesOrder Code" />
                    </div>
                    <div class="col-sm-3 form-group">

                        <label for="LMCode">Machine</label>
                        <input class="form-control" id="MachineCode" aria-describedby="Find Machine" placeholder="Search By Machine Code" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-3">
                        <button type="button" id="C_Search" class="btn btn-primary" onclick ="Search()">Search</button>
                    </div>
                </div>

            </div>

        </fieldset>
        <br />

        <fieldset>
            <legend>List Item</legend>
            <div class="form-group ">
                <div class="col-sm-12">
                    <div id="ListBox" class="form-group">
                        <div class="row">

                            <div class="col-sm-3 form-group">
                                <input class="form-control" id="AddSOCode" aria-describedby="Sales Order For Production" placeholder="Fill Production Based SO" />
                            </div>

                            <div class="col-sm-3 ">

                                <button type="button" id="C_Add" class="btn btn-primary">Add New</button>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <div style="width: 100%; margin: 0 0 0 0; overflow-x: auto;">
                                    <table id="GridPlan" class="table table-striped table-bordered dt-responsive nowrap" width="100%" cellspacing="0">
                                        <thead>
                                            <tr>
                                                <th>Action</th>
                                                <th>No.</th>
                                                <th>Process</th>
                                                <th>SalesOrder</th>
                                                <th>Customer</th>
                                                <th>Product</th>
                                                <th>Stock WH</th>
                                                <th>Stock WP</th>
                                                <th>QTY SO</th>
                                                <th>Material Code</th>
                                                <th>Material Name</th>
                                                <th>Material Grade</th>
                                                <th>QTY</th>
                                                <th>Unit</th>
                                                <th>Tooling Male</th>
                                                <th>Tooling Female</th>
                                                <th>Chamber</th>
                                                <th>M / C</th>
                                                <th>CAV</th>
                                                <th>C / T</th>
                                                <th>Start Date</th>
                                                <th>Start Time</th>
                                                <th>Finish Time</th>
                                                <th>Finish Date</th>
                                                <th>Total Time</th>
                                                <th>Delivery Date</th>
                                                <th>Remark</th>

                                            </tr>
                                        </thead>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </fieldset>

    </form>
</asp:Content>
