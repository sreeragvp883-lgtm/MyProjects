<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminHome.aspx.cs" Inherits="Project.AdminHome" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            width: 51px;
        }
        .auto-style3 {
            width: 205px;
        }
        .auto-style4 {
            width: 51px;
            height: 26px;
        }
        .auto-style5 {
            width: 205px;
            height: 26px;
        }
        .auto-style6 {
            height: 26px;
        }
        .auto-style7 {
            width: 51px;
            height: 114px;
        }
        .auto-style8 {
            width: 205px;
            height: 114px;
        }
        .auto-style9 {
            height: 114px;
        }
        .auto-style10 {
            width: 120%;
            height: 156px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table class="auto-style1">
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">
                        <asp:ScriptManager ID="ScriptManager1" runat="server">
                        </asp:ScriptManager>
                    </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style7"></td>
                    <td class="auto-style8">
                        <table class="auto-style10">
                            <tr>
                    <td class="auto-style3">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">Add Category</asp:LinkButton>
                    </td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                    <td class="auto-style3">
                        <asp:LinkButton ID="LinkButton2" runat="server" OnClick="LinkButton2_Click">Add Product</asp:LinkButton>
                    </td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                    <td class="auto-style5">
                        <asp:LinkButton ID="LinkButton3" runat="server" OnClick="LinkButton3_Click">Edit Category</asp:LinkButton>
                    </td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                    <td class="auto-style5">
                        <asp:LinkButton ID="LinkButton4" runat="server" OnClick="LinkButton4_Click">Edit Product</asp:LinkButton>
                    </td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                    <td class="auto-style5">
                        <asp:LinkButton ID="LinkButton5" runat="server" OnClick="LinkButton5_Click">View Payment Status</asp:LinkButton>
                    </td>
                                <td class="auto-style6"></td>
                                <td class="auto-style6"></td>
                                <td class="auto-style6"></td>
                            </tr>
                            <tr>
                    <td class="auto-style5">
                        <asp:LinkButton ID="LinkButton6" runat="server" OnClick="LinkButton6_Click">View Feedback</asp:LinkButton>
                    </td>
                                <td class="auto-style6">&nbsp;</td>
                                <td class="auto-style6">&nbsp;</td>
                                <td class="auto-style6">&nbsp;</td>
                            </tr>
                        </table>
                    </td>
                    <td class="auto-style9">
                        </td>
                    <td class="auto-style9"></td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style4"></td>
                    <td class="auto-style5">
                        &nbsp;</td>
                    <td class="auto-style6">
                    </td>
                    <td class="auto-style6"></td>
                </tr>
                <tr>
                    <td class="auto-style4"></td>
                    <td class="auto-style5">
                    </td>
                    <td class="auto-style6"></td>
                    <td class="auto-style6"></td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">&nbsp;</td>
                    <td>
&nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">&nbsp;</td>
                    <td>
                        &nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style4"></td>
                    <td class="auto-style5"></td>
                    <td class="auto-style6"></td>
                    <td class="auto-style6"></td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
